using Nop.Core.Domain.Localization;
using Nop.Data;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Plugins;

namespace Nop.Plugin.Misc.InviteFriends;

public class InviteFriendsPlugin : BasePlugin, IMiscPlugin
{
    protected readonly ILanguageService _languageService;
    protected readonly ILocalizationService _localizationService;
    protected readonly IRepository<LocaleStringResource> _resourceRepository;
    protected readonly ISettingService _settingService;
    protected readonly IWebHelper _webHelper;

    public InviteFriendsPlugin(ILanguageService languageService, ILocalizationService localizationService,
        IRepository<LocaleStringResource> resourceRepository, ISettingService settingService, IWebHelper webHelper)
    {
        _languageService = languageService;
        _localizationService = localizationService;
        _resourceRepository = resourceRepository;
        _settingService = settingService;
        _webHelper = webHelper;
    }

    public override string GetConfigurationPageUrl() => $"{_webHelper.GetStoreLocation()}Admin/InviteFriends/Configure";

    public override async Task InstallAsync()
    {
        await _settingService.SaveSettingAsync(new InviteFriendsSettings { Enabled = true, Points = InviteFriendsDefaults.DefaultPoints });

        //one row at a time: a bulk insert can wait for SQL Server memory until it times out, which leaves the plugin half installed
        await _localizationService.DeleteLocaleResourcesAsync(InviteFriendsDefaults.Resources);
        foreach (var language in await _languageService.GetAllLanguagesAsync(true))
            foreach (var (key, (en, ar)) in InviteFriendsDefaults.Texts)
                await _resourceRepository.InsertAsync(new LocaleStringResource
                {
                    LanguageId = language.Id,
                    ResourceName = $"{InviteFriendsDefaults.Resources}.{key}".ToLowerInvariant(),
                    ResourceValue = language.UniqueSeoCode == "ar" ? ar : en
                });
        await base.InstallAsync();
    }

    public override async Task UninstallAsync()
    {
        await _settingService.DeleteSettingAsync<InviteFriendsSettings>();
        await _localizationService.DeleteLocaleResourcesAsync(InviteFriendsDefaults.Resources);
        await base.UninstallAsync();
    }
}
