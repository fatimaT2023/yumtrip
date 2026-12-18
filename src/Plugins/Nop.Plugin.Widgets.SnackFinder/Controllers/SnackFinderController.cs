using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Widgets.SnackFinder.Models;
using Nop.Plugin.Widgets.SnackFinder.Services;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Widgets.SnackFinder.Controllers;

[AuthorizeAdmin]
[Area(AreaNames.ADMIN)]
[AutoValidateAntiforgeryToken]
public class SnackFinderController : BasePluginController
{
    protected readonly ILocalizationService _localizationService;
    protected readonly INotificationService _notificationService;
    protected readonly IProductService _productService;
    protected readonly ISettingService _settingService;

    public SnackFinderController(ILocalizationService localizationService, INotificationService notificationService,
        IProductService productService, ISettingService settingService)
    {
        _localizationService = localizationService;
        _notificationService = notificationService;
        _productService = productService;
        _settingService = settingService;
    }

    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public virtual async Task<IActionResult> Configure()
    {
        var settings = await _settingService.LoadSettingAsync<SnackFinderSettings>();
        var tastes = SnackFinderService.ReadTastes(settings.Tastes);
        var products = await _productService.SearchProductsAsync();

        return View($"{SnackFinderDefaults.ViewPath}Configure.cshtml", new ConfigurationModel
        {
            LowBudget = settings.LowBudget,
            MiddleBudget = settings.MiddleBudget,
            Products = products.OrderBy(p => p.Sku).ThenBy(p => p.Name)
                .Select(p => new ProductTasteModel { Id = p.Id, Name = p.Name, Sku = p.Sku, Taste = tastes.GetValueOrDefault(p.Id, string.Empty) }).ToList()
        });
    }

    [HttpPost]
    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public virtual async Task<IActionResult> Configure(decimal lowBudget, decimal middleBudget, Dictionary<int, string> tastes)
    {
        if (lowBudget <= 0 || middleBudget <= lowBudget)
        {
            _notificationService.ErrorNotification(await _localizationService.GetResourceAsync($"{SnackFinderDefaults.Resources}.Admin.BadBudgets"));
            return RedirectToAction(nameof(Configure));
        }

        //products that aren't on the page (unpublished now) keep their taste
        var settings = await _settingService.LoadSettingAsync<SnackFinderSettings>();
        var saved = SnackFinderService.ReadTastes(settings.Tastes);
        foreach (var (id, taste) in tastes)
            saved[id] = taste ?? string.Empty;

        settings.Tastes = SnackFinderService.WriteTastes(saved);
        settings.LowBudget = lowBudget;
        settings.MiddleBudget = middleBudget;
        await _settingService.SaveSettingAsync(settings);

        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));
        return RedirectToAction(nameof(Configure));
    }
}
