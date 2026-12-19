using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Http;
using Nop.Plugin.Misc.InviteFriends.Domain;
using Nop.Plugin.Misc.InviteFriends.Models;
using Nop.Plugin.Misc.InviteFriends.Services;
using Nop.Services.Catalog;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Helpers;
using Nop.Services.Messages;
using Nop.Services.Orders;
using Nop.Web.Controllers;

namespace Nop.Plugin.Misc.InviteFriends.Controllers;

public class InviteFriendsPublicController : BasePublicController
{
    protected readonly ICurrencyService _currencyService;
    protected readonly ICustomerService _customerService;
    protected readonly IDateTimeHelper _dateTimeHelper;
    protected readonly INotificationService _notificationService;
    protected readonly IOrderTotalCalculationService _orderTotalCalculationService;
    protected readonly IPriceFormatter _priceFormatter;
    protected readonly IWorkContext _workContext;
    protected readonly InviteFriendsSettings _settings;
    protected readonly InviteService _inviteService;
    protected readonly RewardPointsSettings _rewardPointsSettings;

    public InviteFriendsPublicController(ICurrencyService currencyService, ICustomerService customerService, IDateTimeHelper dateTimeHelper,
        INotificationService notificationService, IOrderTotalCalculationService orderTotalCalculationService, IPriceFormatter priceFormatter,
        IWorkContext workContext, InviteFriendsSettings settings, InviteService inviteService, RewardPointsSettings rewardPointsSettings)
    {
        _currencyService = currencyService;
        _customerService = customerService;
        _dateTimeHelper = dateTimeHelper;
        _notificationService = notificationService;
        _orderTotalCalculationService = orderTotalCalculationService;
        _priceFormatter = priceFormatter;
        _workContext = workContext;
        _settings = settings;
        _inviteService = inviteService;
        _rewardPointsSettings = rewardPointsSettings;
    }

    protected void Remember(string name, string code, int days) => Response.Cookies.Append(name, code, new CookieOptions
    {
        Expires = DateTimeOffset.UtcNow.AddDays(days),
        HttpOnly = true,
        IsEssential = true,
        SameSite = SameSiteMode.Lax,
        Secure = Request.IsHttps
    });

    /// <summary>The customer's own page</summary>
    public virtual async Task<IActionResult> Index()
    {
        if (!_inviteService.IsOn)
            return RedirectToRoute(NopRouteNames.General.HOMEPAGE);

        var customer = await _workContext.GetCurrentCustomerAsync();
        if (!await _customerService.IsRegisteredAsync(customer))
            return Challenge();

        var code = await _inviteService.GetCodeAsync(customer.Id);
        Remember(InviteFriendsDefaults.OwnCookie, code, 365);

        var mine = _inviteService.Referrals.Where(referral => referral.InviterId == customer.Id);
        var rewarded = mine.Where(referral => referral.StatusId == (int)ReferralStatus.Rewarded);
        var joined = await mine.CountAsync();
        var invites = new List<InviteModel>();
        foreach (var referral in await mine.OrderByDescending(referral => referral.Id).Take(InviteFriendsDefaults.ListSize).ToListAsync())
        {
            var date = await _dateTimeHelper.ConvertToUserTimeAsync(referral.CreatedOnUtc, DateTimeKind.Utc);
            invites.Add(new(joined - invites.Count, date.ToString("d MMMM yyyy"), (ReferralStatus)referral.StatusId, referral.Points));
        }

        var worth = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(
            await _orderTotalCalculationService.ConvertRewardPointsToAmountAsync(_settings.Points), await _workContext.GetWorkingCurrencyAsync());

        return View($"{InviteFriendsDefaults.ViewPath}Index.cshtml", new InvitePageModel
        {
            Link = Url.RouteUrl(InviteFriendsDefaults.LinkRoute, new { code }, Request.Scheme),
            Points = _settings.Points,
            Worth = worth > 0 ? await _priceFormatter.FormatPriceAsync(worth, true, false) : null,
            ValidDays = _rewardPointsSettings.PurchasesPointsValidity ?? 0,
            Joined = joined,
            Rewarded = await rewarded.CountAsync(),
            Earned = await rewarded.SumAsync(referral => referral.Points),
            Invites = invites
        });
    }

    /// <summary>The personal link, opened by a friend</summary>
    public virtual async Task<IActionResult> Open(string code)
    {
        var inviter = _inviteService.IsOn ? await _inviteService.GetInviterAsync(code) : null;
        if (inviter == null)
            return RedirectToRoute(NopRouteNames.General.HOMEPAGE);

        var customer = await _workContext.GetCurrentCustomerAsync();
        if (await _customerService.IsRegisteredAsync(customer))
        {
            _notificationService.SuccessNotification(await _inviteService.TextAsync(customer.Id == inviter.Id ? "OwnLink" : "ExistingAccount"));
            return RedirectToRoute(InviteFriendsDefaults.PageRoute);
        }

        Remember(InviteFriendsDefaults.InviteCookie, code, InviteFriendsDefaults.InviteCookieDays);
        _notificationService.SuccessNotification(await _inviteService.TextAsync("Welcome"));
        return RedirectToRoute(NopRouteNames.Standard.REGISTER);
    }
}
