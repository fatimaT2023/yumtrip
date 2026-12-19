using Microsoft.AspNetCore.Mvc;
using Nop.Core.Domain.Customers;
using Nop.Plugin.Misc.InviteFriends.Domain;
using Nop.Plugin.Misc.InviteFriends.Models;
using Nop.Plugin.Misc.InviteFriends.Services;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Services.Customers;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Orders;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Misc.InviteFriends.Controllers;

[AuthorizeAdmin]
[Area(AreaNames.ADMIN)]
[AutoValidateAntiforgeryToken]
public class InviteFriendsController : BasePluginController
{
    protected readonly ICustomerService _customerService;
    protected readonly IDateTimeHelper _dateTimeHelper;
    protected readonly ILocalizationService _localizationService;
    protected readonly INotificationService _notificationService;
    protected readonly IOrderService _orderService;
    protected readonly IOrderTotalCalculationService _orderTotalCalculationService;
    protected readonly IPriceFormatter _priceFormatter;
    protected readonly ISettingService _settingService;
    protected readonly InviteService _inviteService;
    protected readonly RewardPointsSettings _rewardPointsSettings;

    public InviteFriendsController(ICustomerService customerService, IDateTimeHelper dateTimeHelper, ILocalizationService localizationService,
        INotificationService notificationService, IOrderService orderService, IOrderTotalCalculationService orderTotalCalculationService,
        IPriceFormatter priceFormatter, ISettingService settingService, InviteService inviteService, RewardPointsSettings rewardPointsSettings)
    {
        _customerService = customerService;
        _dateTimeHelper = dateTimeHelper;
        _localizationService = localizationService;
        _notificationService = notificationService;
        _orderService = orderService;
        _orderTotalCalculationService = orderTotalCalculationService;
        _priceFormatter = priceFormatter;
        _settingService = settingService;
        _inviteService = inviteService;
        _rewardPointsSettings = rewardPointsSettings;
    }

    [CheckPermission(StandardPermission.Configuration.MANAGE_PLUGINS)]
    public virtual async Task<IActionResult> Configure()
    {
        var settings = await _settingService.LoadSettingAsync<InviteFriendsSettings>();
        var referrals = new List<AdminReferralModel>();
        foreach (var referral in await _inviteService.Referrals.OrderByDescending(row => row.Id).Take(InviteFriendsDefaults.AdminListSize).ToListAsync())
        {
            var order = referral.OrderId > 0 ? await _orderService.GetOrderByIdAsync(referral.OrderId.Value) : null;
            referrals.Add(new(referral.InviterId, (await _customerService.GetCustomerByIdAsync(referral.InviterId))?.Email,
                referral.FriendId, (await _customerService.GetCustomerByIdAsync(referral.FriendId))?.Email,
                (await _dateTimeHelper.ConvertToUserTimeAsync(referral.CreatedOnUtc, DateTimeKind.Utc)).ToString("g"),
                (ReferralStatus)referral.StatusId, referral.Points, order?.Id, order?.CustomOrderNumber));
        }

        return View($"{InviteFriendsDefaults.ViewPath}Configure.cshtml", new ConfigurationModel
        {
            Enabled = settings.Enabled,
            Points = settings.Points,
            Worth = await _priceFormatter.FormatPriceAsync(await _orderTotalCalculationService.ConvertRewardPointsToAmountAsync(settings.Points), true, false),
            RewardPointsOn = _rewardPointsSettings.Enabled,
            Referrals = referrals
        });
    }

    [HttpPost]
    [CheckPermission(StandardPermission.Configuration.MANAGE_PLUGINS)]
    public virtual async Task<IActionResult> Configure(bool enabled, int points)
    {
        if (points is < 1 or > InviteFriendsDefaults.MaxPoints)
        {
            _notificationService.ErrorNotification(string.Format(
                await _localizationService.GetResourceAsync($"{InviteFriendsDefaults.Resources}.Admin.Points.Bad"), InviteFriendsDefaults.MaxPoints));
            return RedirectToAction(nameof(Configure));
        }

        await _settingService.SaveSettingAsync(new InviteFriendsSettings { Enabled = enabled, Points = points });
        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));
        return RedirectToAction(nameof(Configure));
    }
}
