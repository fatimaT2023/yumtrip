using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Data;
using Nop.Plugin.Widgets.SavedMixes.Domain;
using Nop.Plugin.Widgets.SavedMixes.Models;
using Nop.Services.Catalog;
using Nop.Services.Directory;
using Nop.Services.Localization;
using Nop.Services.Media;
using Nop.Services.Orders;
using Nop.Services.Security;
using Nop.Services.Stores;
using Nop.Services.Tax;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.Widgets.SavedMixes.Services;

/// <summary>Saves mixes and shows them with the store's current prices and stock</summary>
public class MixService
{
    protected readonly IAclService _aclService;
    protected readonly ICategoryService _categoryService;
    protected readonly ICurrencyService _currencyService;
    protected readonly ILocalizationService _localizationService;
    protected readonly INopUrlHelper _nopUrlHelper;
    protected readonly IPictureService _pictureService;
    protected readonly IPriceCalculationService _priceCalculationService;
    protected readonly IPriceFormatter _priceFormatter;
    protected readonly IProductService _productService;
    protected readonly IRepository<Mix> _mixRepository;
    protected readonly IRepository<MixItem> _itemRepository;
    protected readonly IShoppingCartService _shoppingCartService;
    protected readonly IStoreContext _storeContext;
    protected readonly IStoreMappingService _storeMappingService;
    protected readonly ITaxService _taxService;
    protected readonly IWorkContext _workContext;

    public MixService(IAclService aclService, ICategoryService categoryService, ICurrencyService currencyService,
        ILocalizationService localizationService, INopUrlHelper nopUrlHelper, IPictureService pictureService,
        IPriceCalculationService priceCalculationService, IPriceFormatter priceFormatter, IProductService productService,
        IRepository<Mix> mixRepository, IRepository<MixItem> itemRepository, IShoppingCartService shoppingCartService,
        IStoreContext storeContext, IStoreMappingService storeMappingService, ITaxService taxService, IWorkContext workContext)
    {
        _aclService = aclService;
        _categoryService = categoryService;
        _currencyService = currencyService;
        _localizationService = localizationService;
        _nopUrlHelper = nopUrlHelper;
        _pictureService = pictureService;
        _priceCalculationService = priceCalculationService;
        _priceFormatter = priceFormatter;
        _productService = productService;
        _mixRepository = mixRepository;
        _itemRepository = itemRepository;
        _shoppingCartService = shoppingCartService;
        _storeContext = storeContext;
        _storeMappingService = storeMappingService;
        _taxService = taxService;
        _workContext = workContext;
    }

    public virtual Task<string> TextAsync(string key) => _localizationService.GetResourceAsync($"{SavedMixesDefaults.Resources}.{key}");

    #region Choices

    /// <summary>Reads "48-1,50-2" (product id - quantity)</summary>
    public static Dictionary<int, int> Read(string items) => Clean((items ?? string.Empty).Split(',')
        .Select(pair => pair.Split('-'))
        .Select(pair => (int.TryParse(pair[0], out var id) ? id : 0, pair.Length > 1 && int.TryParse(pair[1], out var quantity) ? quantity : 1)));

    public static string Write(IEnumerable<KeyValuePair<int, int>> items) => string.Join(',', items.Select(item => $"{item.Key}-{item.Value}"));

    public static Dictionary<int, int> Clean(IEnumerable<(int Id, int Quantity)> items) => items
        .Where(item => item.Id > 0 && item.Quantity > 0)
        .GroupBy(item => item.Id)
        .Take(SavedMixesDefaults.MaxItems)
        .ToDictionary(group => group.Key, group => (int)Math.Min(group.Sum(item => (long)item.Quantity), SavedMixesDefaults.MaxQuantity));

    public static Dictionary<int, int> Clean(IEnumerable<MixItem> items) => Clean(items.Select(item => (item.ProductId, item.Quantity)));

    public virtual async Task<Dictionary<int, int>> GetCartAsync()
    {
        var cart = await _shoppingCartService.GetShoppingCartAsync(await _workContext.GetCurrentCustomerAsync(),
            ShoppingCartType.ShoppingCart, (await _storeContext.GetCurrentStoreAsync()).Id);
        return Clean(cart.Select(item => (item.ProductId, item.Quantity)));
    }

    #endregion

    #region Saved mixes

    /// <summary>A mix, only when it belongs to this customer</summary>
    public virtual async Task<Mix> GetAsync(int id, Customer customer)
        => (await _mixRepository.GetAllAsync(query => query.Where(mix => mix.Id == id && mix.CustomerId == customer.Id))).FirstOrDefault();

    public virtual Task<IList<Mix>> GetAllAsync(Customer customer)
        => _mixRepository.GetAllAsync(query => query.Where(mix => mix.CustomerId == customer.Id).OrderByDescending(mix => mix.UpdatedOnUtc));

    public virtual Task<IList<MixItem>> GetItemsAsync(params int[] mixIds)
        => _itemRepository.GetAllAsync(query => query.Where(item => mixIds.Contains(item.MixId)).OrderBy(item => item.DisplayOrder).ThenBy(item => item.Id));

    /// <summary>Saves a new mix, or replaces the name and products of an existing one</summary>
    public virtual async Task<Mix> SaveAsync(Mix mix, Customer customer, string name, Dictionary<int, int> items)
    {
        var products = (await _productService.GetProductsByIdsAsync(items.Keys.ToArray())).ToDictionary(product => product.Id);
        var old = mix is null ? [] : await GetItemsAsync(mix.Id);
        var rows = new List<MixItem>();
        foreach (var (id, quantity) in items)
        {
            var before = old.FirstOrDefault(item => item.ProductId == id);
            if (!products.TryGetValue(id, out var product) && before is null)
                continue;
            rows.Add(new()
            {
                ProductId = id,
                Quantity = quantity,
                SavedPrice = product is null ? before.SavedPrice : await GetPriceAsync(product, customer, 1),
                DisplayOrder = rows.Count
            });
        }
        if (rows.Count == 0)
            return null;

        if (mix is null)
        {
            mix = new() { CustomerId = customer.Id, Name = name, CreatedOnUtc = DateTime.UtcNow, UpdatedOnUtc = DateTime.UtcNow };
            await _mixRepository.InsertAsync(mix);
        }
        else
        {
            mix.Name = name;
            mix.UpdatedOnUtc = DateTime.UtcNow;
            await _mixRepository.UpdateAsync(mix);
        }

        //one row at a time: a bulk insert needs a share of SQL Server's memory, and can wait for it
        foreach (var row in rows)
        {
            row.MixId = mix.Id;
            await _itemRepository.InsertAsync(row);
        }
        var oldIds = old.Select(item => item.Id).ToArray();
        if (oldIds.Length > 0)
            await _itemRepository.DeleteAsync(item => oldIds.Contains(item.Id));
        return mix;
    }

    public virtual async Task DeleteAsync(Mix mix)
    {
        await _itemRepository.DeleteAsync(item => item.MixId == mix.Id);
        await _mixRepository.DeleteAsync(mix);
    }

    public virtual async Task DeleteAllAsync(int customerId)
    {
        foreach (var mix in await _mixRepository.GetAllAsync(query => query.Where(mix => mix.CustomerId == customerId)))
            await DeleteAsync(mix);
    }

    #endregion

    #region Current prices and stock

    /// <summary>Price of one, in the primary store currency, as the catalog shows it to this customer</summary>
    protected virtual async Task<decimal> GetPriceAsync(Product product, Customer customer, int quantity)
    {
        var (_, price, _, _) = await _priceCalculationService.GetFinalPriceAsync(product, customer, await _storeContext.GetCurrentStoreAsync(), quantity: quantity);
        return (await _taxService.GetProductPriceAsync(product, price, customer)).price;
    }

    protected virtual async Task<(MixItemState State, int Left)> GetStateAsync(Product product, int quantity)
    {
        if (product is null || product.Deleted || !product.Published || product.DisableBuyButton || product.CallForPrice
            || product.ProductType != ProductType.SimpleProduct || !_productService.ProductIsAvailable(product)
            || !await _aclService.AuthorizeAsync(product) || !await _storeMappingService.AuthorizeAsync(product))
            return (MixItemState.Gone, 0);

        if (product.ManageInventoryMethod != ManageInventoryMethod.ManageStock || product.BackorderMode != BackorderMode.NoBackorders)
            return (MixItemState.Available, 0);

        var left = await _productService.GetTotalStockQuantityAsync(product);
        return left <= 0 ? (MixItemState.Out, 0) : (left < quantity ? MixItemState.Limited : MixItemState.Available, left);
    }

    public virtual async Task<List<MixItemModel>> PrepareItemsAsync(IEnumerable<KeyValuePair<int, int>> items, IEnumerable<MixItem> saved = null)
    {
        var customer = await _workContext.GetCurrentCustomerAsync();
        var currency = await _workContext.GetWorkingCurrencyAsync();
        var savedPrices = (saved ?? []).GroupBy(item => item.ProductId).ToDictionary(group => group.Key, group => group.First().SavedPrice);
        var list = items.ToList();
        var products = (await _productService.GetProductsByIdsAsync(list.Select(item => item.Key).ToArray())).ToDictionary(product => product.Id);
        var models = new List<MixItemModel>();

        foreach (var (id, quantity) in list)
        {
            var product = products.GetValueOrDefault(id);
            var (state, left) = await GetStateAsync(product, quantity);
            //a product that isn't in the store is only worth showing when the customer saved it before
            if (state == MixItemState.Gone && !savedPrices.ContainsKey(id))
                continue;

            var model = new MixItemModel { ProductId = id, Quantity = quantity, State = state, Left = left, Name = $"#{id}" };
            models.Add(model);
            if (product is null)
                continue;

            model.Name = await _localizationService.GetLocalizedAsync(product, p => p.Name);
            model.Picture = await _pictureService.GetPictureUrlAsync((await _productService.GetProductPicturesByProductIdAsync(id)).FirstOrDefault()?.PictureId ?? 0, 415);
            if (state == MixItemState.Gone)
                continue;

            model.Url = await _nopUrlHelper.RouteGenericUrlAsync(product);
            var price = await GetPriceAsync(product, customer, 1);
            model.Price = await FormatAsync(await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(price, currency));
            if (savedPrices.TryGetValue(id, out var savedPrice))
            {
                var old = await FormatAsync(await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(savedPrice, currency));
                //compare what the customer reads, so a rounding difference is not reported as a change
                if (old != model.Price)
                    model.OldPrice = old;
            }

            if (model.Buyable > 0)
                model.Subtotal = model.Buyable * (model.Buyable == 1 ? price : await GetPriceAsync(product, customer, model.Buyable));
        }
        return models;
    }

    public virtual Task<string> FormatAsync(decimal amount) => _priceFormatter.FormatPriceAsync(amount, true, false);

    /// <summary>Converts the sum, not each price, so the total is the same as in the cart</summary>
    public virtual async Task<string> TotalAsync(decimal total)
        => await FormatAsync(await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(total, await _workContext.GetWorkingCurrencyAsync()));

    public virtual Task<string> TotalAsync(IEnumerable<MixItemModel> items) => TotalAsync(items.Sum(item => item.Subtotal));

    #endregion

    /// <summary>The products that a customer can add to a mix</summary>
    public virtual async Task<PickerModel> FindAsync(string keywords, int region, int page)
    {
        var products = await _productService.SearchProductsAsync(Math.Max(page, 0), SavedMixesDefaults.PickerSize,
            categoryIds: region > 0 ? [region] : null, storeId: (await _storeContext.GetCurrentStoreAsync()).Id,
            productType: ProductType.SimpleProduct, visibleIndividuallyOnly: true,
            keywords: string.IsNullOrWhiteSpace(keywords) ? null : keywords.Trim(), languageId: (await _workContext.GetWorkingLanguageAsync()).Id);

        return new()
        {
            Products = await PrepareItemsAsync(products.Select(product => new KeyValuePair<int, int>(product.Id, 1))),
            NextPage = products.HasNextPage ? products.PageIndex + 1 : null
        };
    }

    public virtual async Task<List<(int, string)>> GetRegionsAsync()
    {
        var regions = new List<(int, string)>();
        foreach (var region in await _categoryService.GetAllCategoriesByParentCategoryIdAsync(0))
            regions.Add((region.Id, await _localizationService.GetLocalizedAsync(region, category => category.Name)));
        return regions;
    }

    /// <summary>Adds what is available to the cart and says what was left out</summary>
    public virtual async Task<(int Added, decimal Total, List<string> Notes)> AddToCartAsync(Dictionary<int, int> items, IEnumerable<MixItem> saved)
    {
        var customer = await _workContext.GetCurrentCustomerAsync();
        var store = await _storeContext.GetCurrentStoreAsync();
        var notes = new List<string>();
        var (added, total) = (0, 0M);

        foreach (var item in await PrepareItemsAsync(items, saved))
        {
            if (item.Buyable == 0)
            {
                notes.Add($"{item.Name}: {await TextAsync(item.State.ToString())}");
                continue;
            }
            var warnings = await _shoppingCartService.AddToCartAsync(customer, await _productService.GetProductByIdAsync(item.ProductId),
                ShoppingCartType.ShoppingCart, store.Id, quantity: item.Buyable);
            if (warnings.Any())
            {
                notes.Add($"{item.Name}: {string.Join(' ', warnings)}");
                continue;
            }
            added += item.Buyable;
            total += item.Subtotal;
            if (item.State == MixItemState.Limited)
                notes.Add(string.Format(await TextAsync("AddedLess"), item.Name, item.Buyable));
        }
        return (added, total, notes);
    }
}
