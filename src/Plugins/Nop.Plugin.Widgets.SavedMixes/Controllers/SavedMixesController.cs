using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.WebUtilities;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Core.Http;
using Nop.Plugin.Widgets.SavedMixes.Domain;
using Nop.Plugin.Widgets.SavedMixes.Models;
using Nop.Plugin.Widgets.SavedMixes.Services;
using Nop.Services.Customers;
using Nop.Services.Localization;
using Nop.Services.Orders;
using Nop.Services.Security;
using Nop.Web.Components;
using Nop.Web.Controllers;

namespace Nop.Plugin.Widgets.SavedMixes.Controllers;

public class SavedMixesController : BasePublicController
{
    protected const string Views = SavedMixesDefaults.ViewPath;

    protected readonly ICustomerService _customerService;
    protected readonly ILocalizationService _localizationService;
    protected readonly IPermissionService _permissionService;
    protected readonly IShoppingCartService _shoppingCartService;
    protected readonly IStoreContext _storeContext;
    protected readonly IWorkContext _workContext;
    protected readonly MixService _mixService;
    protected readonly ShoppingCartSettings _shoppingCartSettings;

    public SavedMixesController(ICustomerService customerService, ILocalizationService localizationService, IPermissionService permissionService,
        IShoppingCartService shoppingCartService, IStoreContext storeContext, IWorkContext workContext, MixService mixService, ShoppingCartSettings shoppingCartSettings)
    {
        _customerService = customerService;
        _localizationService = localizationService;
        _permissionService = permissionService;
        _shoppingCartService = shoppingCartService;
        _storeContext = storeContext;
        _workContext = workContext;
        _mixService = mixService;
        _shoppingCartSettings = shoppingCartSettings;
    }

    protected virtual async Task<(Customer Customer, bool IsGuest)> GetCustomerAsync()
    {
        var customer = await _workContext.GetCurrentCustomerAsync();
        return (customer, !await _customerService.IsRegisteredAsync(customer));
    }

    protected static string CleanName(string name)
    {
        name = string.Join(' ', (name ?? string.Empty).Split((char[])null, StringSplitOptions.RemoveEmptyEntries));
        return name.Length > SavedMixesDefaults.NameLength ? name[..SavedMixesDefaults.NameLength].Trim() : name;
    }

    /// <summary>The quantities on screen, sent as qty[product id]</summary>
    protected virtual Dictionary<int, int> ReadForm() => MixService.Clean(Request.Form
        .Where(field => field.Key.StartsWith("qty[") && field.Key.EndsWith(']'))
        .Select(field => (int.TryParse(field.Key[4..^1], out var id) ? id : 0, int.TryParse(field.Value.ToString(), out var quantity) ? quantity : 0)));

    //one value without "&": the page shown after registering cuts the return address at the first "&"
    protected static string Keep(Dictionary<int, int> items, string name) => $"{MixService.Write(items)}~{WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(name))}";

    protected static (string Items, string Name) ReadKept(string keep)
    {
        var parts = keep.Split('~');
        try
        {
            return (parts[0], parts.Length > 1 ? Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(parts[1])) : null);
        }
        catch (FormatException)
        {
            return (parts[0], null);
        }
    }

    protected virtual async Task<IActionResult> EditorAsync(int id, string name, Dictionary<int, int> items, IList<MixItem> saved, bool isGuest, string notice = null, string error = null)
    {
        var model = new MixModel
        {
            Id = id,
            Name = name,
            Items = await _mixService.PrepareItemsAsync(items, saved),
            IsGuest = isGuest,
            Notice = notice,
            Error = error,
            Regions = await _mixService.GetRegionsAsync(),
            Picker = await _mixService.FindAsync(null, 0, 0)
        };
        model.Total = await _mixService.TotalAsync(model.Items);
        return View(Views + "Edit.cshtml", model);
    }

    public virtual async Task<IActionResult> List(int saved = 0, bool deleted = false)
    {
        var (customer, isGuest) = await GetCustomerAsync();
        if (isGuest)
            return Challenge();

        var mixes = await _mixService.GetAllAsync(customer);
        var items = (await _mixService.GetItemsAsync(mixes.Select(mix => mix.Id).ToArray())).ToLookup(item => item.MixId);
        var model = new MixListModel { SavedId = saved };
        foreach (var mix in mixes)
        {
            var rows = items[mix.Id].ToList();
            var shown = await _mixService.PrepareItemsAsync(MixService.Clean(rows), rows);
            model.Mixes.Add(new() { Id = mix.Id, Name = mix.Name, Items = shown, Total = await _mixService.TotalAsync(shown) });
        }
        if (mixes.FirstOrDefault(mix => mix.Id == saved) is { } last)
            model.Notice = string.Format(await _mixService.TextAsync("Saved"), last.Name);
        else if (deleted)
            model.Notice = await _mixService.TextAsync("Deleted");
        return View(Views + "List.cshtml", model);
    }

    //the choices are in the address, so they are still there after signing in or registering
    public virtual async Task<IActionResult> New(string items, string name, string from, string keep)
    {
        if (keep is not null)
            (items, name) = ReadKept(keep);
        var (_, isGuest) = await GetCustomerAsync();
        return await EditorAsync(0, CleanName(name), from == "cart" ? await _mixService.GetCartAsync() : MixService.Read(items), null, isGuest,
            keep is not null && !isGuest ? await _mixService.TextAsync("BackFromLogin") : null);
    }

    public virtual async Task<IActionResult> Edit(int id, string items, string name, string keep)
    {
        if (keep is not null)
            (items, name) = ReadKept(keep);
        var (customer, isGuest) = await GetCustomerAsync();
        if (isGuest)
            return Challenge();
        if (await _mixService.GetAsync(id, customer) is not { } mix)
            return InvokeHttp404();

        var saved = await _mixService.GetItemsAsync(id);
        return await EditorAsync(id, string.IsNullOrWhiteSpace(name) ? mix.Name : CleanName(name),
            items is null ? MixService.Clean(saved) : MixService.Read(items), saved, false,
            keep is not null ? await _mixService.TextAsync("BackFromLogin") : null);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public virtual async Task<IActionResult> Save(int id, string name, string go)
    {
        var (customer, isGuest) = await GetCustomerAsync();
        var items = ReadForm();
        name = CleanName(name);

        if (isGuest)
        {
            var values = new RouteValueDictionary { ["keep"] = Keep(items, name) };
            if (id > 0)
                values["id"] = id;
            return RedirectToRoute(go == "register" ? NopRouteNames.Standard.REGISTER : NopRouteNames.General.LOGIN,
                new { returnUrl = Url.RouteUrl(SavedMixesDefaults.Route + (id > 0 ? "Edit" : "New"), values) });
        }

        var mix = id > 0 ? await _mixService.GetAsync(id, customer) : null;
        if (id > 0 && mix is null)
            return InvokeHttp404();
        var saved = mix is null ? null : await _mixService.GetItemsAsync(id);

        string error;
        if (name.Length == 0)
            error = await _mixService.TextAsync("NameNeeded");
        else if (mix is null && (await _mixService.GetAllAsync(customer)).Count >= SavedMixesDefaults.MaxMixes)
            error = string.Format(await _mixService.TextAsync("TooMany"), SavedMixesDefaults.MaxMixes);
        else if (items.Count > 0 && await _mixService.SaveAsync(mix, customer, name, items) is { } done)
            return RedirectToRoute(SavedMixesDefaults.Route + "List", new { saved = done.Id });
        else
            error = await _mixService.TextAsync("ItemsNeeded");

        return await EditorAsync(id, name, items, saved, false, error: error);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public virtual async Task<IActionResult> Delete(int id)
    {
        var (customer, isGuest) = await GetCustomerAsync();
        if (isGuest)
            return Challenge();
        if (await _mixService.GetAsync(id, customer) is not { } mix)
            return InvokeHttp404();
        await _mixService.DeleteAsync(mix);
        return RedirectToRoute(SavedMixesDefaults.Route + "List", new { deleted = true });
    }

    /// <summary>Adds the mix on screen, or the saved one when only its id is sent</summary>
    [HttpPost, ValidateAntiForgeryToken]
    public virtual async Task<IActionResult> Cart(int id)
    {
        var (customer, isGuest) = await GetCustomerAsync();
        IList<MixItem> saved = id > 0 && !isGuest && await _mixService.GetAsync(id, customer) is not null ? await _mixService.GetItemsAsync(id) : [];
        var items = ReadForm();
        if (items.Count == 0)
            items = MixService.Clean(saved);

        var (added, total, notes) = await _permissionService.AuthorizeAsync(StandardPermission.PublicStore.ENABLE_SHOPPING_CART)
            ? await _mixService.AddToCartAsync(items, saved)
            : (0, 0M, new List<string>());

        if (Request.Headers.XRequestedWith != "XMLHttpRequest")
            return RedirectToRoute(NopRouteNames.General.CART);

        if (added == 0 && notes.Count == 0)
            notes.Add(await _mixService.TextAsync("Nothing"));
        var cart = await _shoppingCartService.GetShoppingCartAsync(customer, ShoppingCartType.ShoppingCart, (await _storeContext.GetCurrentStoreAsync()).Id);
        return Json(new
        {
            success = added > 0,
            notes,
            total = await _mixService.TotalAsync(total),
            updatetopcartsectionhtml = string.Format(await _localizationService.GetResourceAsync("ShoppingCart.HeaderQuantity"), cart.Sum(item => item.Quantity)),
            updateflyoutcartsectionhtml = _shoppingCartSettings.MiniShoppingCartEnabled ? await RenderViewComponentToStringAsync(typeof(FlyoutShoppingCartViewComponent)) : string.Empty
        });
    }

    public virtual async Task<IActionResult> Find(string q, int region = 0, int page = 0)
        => PartialView(Views + "_Picker.cshtml", await _mixService.FindAsync(q, region, page));

    /// <summary>Current total and stock for the quantities on screen</summary>
    public virtual async Task<IActionResult> Total(string items)
    {
        var models = await _mixService.PrepareItemsAsync(MixService.Read(items));
        var left = await _mixService.TextAsync("Left");
        return Json(new
        {
            total = await _mixService.TotalAsync(models),
            limited = models.Where(item => item.State == MixItemState.Limited).ToDictionary(item => item.ProductId.ToString(), item => string.Format(left, item.Left))
        });
    }
}
