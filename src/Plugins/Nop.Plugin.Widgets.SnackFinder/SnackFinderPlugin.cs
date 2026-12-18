using Nop.Core;
using Nop.Core.Domain.Cms;
using Nop.Plugin.Widgets.SnackFinder.Components;
using Nop.Plugin.Widgets.SnackFinder.Services;
using Nop.Services.Catalog;
using Nop.Services.Cms;
using Nop.Services.Configuration;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.Widgets.SnackFinder;

public class SnackFinderPlugin : BasePlugin, IWidgetPlugin
{
    protected readonly ILanguageService _languageService;
    protected readonly ILocalizationService _localizationService;
    protected readonly IProductService _productService;
    protected readonly ISettingService _settingService;
    protected readonly IWebHelper _webHelper;
    protected readonly WidgetSettings _widgetSettings;

    public SnackFinderPlugin(ILanguageService languageService, ILocalizationService localizationService, IProductService productService,
        ISettingService settingService, IWebHelper webHelper, WidgetSettings widgetSettings)
    {
        _languageService = languageService;
        _localizationService = localizationService;
        _productService = productService;
        _settingService = settingService;
        _webHelper = webHelper;
        _widgetSettings = widgetSettings;
    }

    public bool HideInWidgetList => false;

    public Task<IList<string>> GetWidgetZonesAsync()
        => Task.FromResult<IList<string>>(new List<string> { PublicWidgetZones.HomepageBeforeProducts });

    public Type GetWidgetViewComponent(string widgetZone) => typeof(SnackFinderViewComponent);

    public override string GetConfigurationPageUrl() => $"{_webHelper.GetStoreLocation()}Admin/SnackFinder/Configure";

    public override async Task InstallAsync()
    {
        var products = await _productService.SearchProductsAsync(showHidden: true);
        var tastes = products
            .Where(p => p.Sku?.StartsWith("YT-", StringComparison.OrdinalIgnoreCase) == true)
            .ToDictionary(p => p.Id, p => SnackFinderDefaults.TasteBySku.GetValueOrDefault(p.Sku, "sweet"));

        await _settingService.SaveSettingAsync(new SnackFinderSettings
        {
            Tastes = SnackFinderService.WriteTastes(tastes),
            LowBudget = 2M,
            MiddleBudget = 3.5M
        });

        await _localizationService.AddOrUpdateLocaleResourceAsync(
            SnackFinderDefaults.Texts.ToDictionary(t => $"{SnackFinderDefaults.Resources}.{t.Key}", t => t.Value.En));
        foreach (var language in (await _languageService.GetAllLanguagesAsync(true)).Where(l => l.UniqueSeoCode == "ar"))
            await _localizationService.AddOrUpdateLocaleResourceAsync(
                SnackFinderDefaults.Texts.ToDictionary(t => $"{SnackFinderDefaults.Resources}.{t.Key}", t => t.Value.Ar), language.Id);

        if (!_widgetSettings.ActiveWidgetSystemNames.Contains(SnackFinderDefaults.SystemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Add(SnackFinderDefaults.SystemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }

        await base.InstallAsync();
    }

    public override async Task UninstallAsync()
    {
        await _settingService.DeleteSettingAsync<SnackFinderSettings>();
        await _localizationService.DeleteLocaleResourcesAsync(SnackFinderDefaults.Resources);

        if (_widgetSettings.ActiveWidgetSystemNames.Remove(SnackFinderDefaults.SystemName))
            await _settingService.SaveSettingAsync(_widgetSettings);

        await base.UninstallAsync();
    }
}
