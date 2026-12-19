using Nop.Core.Domain.Cms;
using Nop.Core.Domain.Localization;
using Nop.Data;
using Nop.Plugin.Widgets.SavedMixes.Components;
using Nop.Services.Cms;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.Widgets.SavedMixes;

public class SavedMixesPlugin : BasePlugin, IWidgetPlugin
{
    protected readonly ILanguageService _languageService;
    protected readonly ILocalizationService _localizationService;
    protected readonly IRepository<LocaleStringResource> _resourceRepository;
    protected readonly ISettingService _settingService;
    protected readonly WidgetSettings _widgetSettings;

    public SavedMixesPlugin(ILanguageService languageService, ILocalizationService localizationService,
        IRepository<LocaleStringResource> resourceRepository, ISettingService settingService, WidgetSettings widgetSettings)
    {
        _languageService = languageService;
        _localizationService = localizationService;
        _resourceRepository = resourceRepository;
        _settingService = settingService;
        _widgetSettings = widgetSettings;
    }

    public bool HideInWidgetList => false;

    public Task<IList<string>> GetWidgetZonesAsync() => Task.FromResult<IList<string>>(new List<string>
    {
        PublicWidgetZones.OrderSummaryContentDeals,
        PublicWidgetZones.BodyEndHtmlTagBefore
    });

    public Type GetWidgetViewComponent(string widgetZone) => typeof(SavedMixesViewComponent);

    public override async Task InstallAsync()
    {
        //one row at a time: a bulk insert can wait for SQL Server memory until it times out, which leaves the plugin half installed
        await _localizationService.DeleteLocaleResourcesAsync(SavedMixesDefaults.Resources);
        foreach (var language in await _languageService.GetAllLanguagesAsync(true))
            foreach (var (key, (en, ar)) in SavedMixesDefaults.Texts)
                await _resourceRepository.InsertAsync(new LocaleStringResource
                {
                    LanguageId = language.Id,
                    ResourceName = $"{SavedMixesDefaults.Resources}.{key}".ToLowerInvariant(),
                    ResourceValue = language.UniqueSeoCode == "ar" ? ar : en
                });

        if (!_widgetSettings.ActiveWidgetSystemNames.Contains(SavedMixesDefaults.SystemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Add(SavedMixesDefaults.SystemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }
        await base.InstallAsync();
    }

    public override async Task UninstallAsync()
    {
        await _localizationService.DeleteLocaleResourcesAsync(SavedMixesDefaults.Resources);
        if (_widgetSettings.ActiveWidgetSystemNames.Remove(SavedMixesDefaults.SystemName))
            await _settingService.SaveSettingAsync(_widgetSettings);
        await base.UninstallAsync();
    }
}
