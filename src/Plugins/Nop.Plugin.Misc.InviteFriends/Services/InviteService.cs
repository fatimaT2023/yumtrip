using System.Security.Cryptography;
using LinqToDB;
using LinqToDB.Async;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Data;
using Nop.Plugin.Misc.InviteFriends.Domain;
using Nop.Services.Customers;
using Nop.Services.Localization;
using Nop.Services.Orders;

namespace Nop.Plugin.Misc.InviteFriends.Services;

public class InviteService
{
    protected readonly ICustomerService _customerService;
    protected readonly ILocalizationService _localizationService;
    protected readonly IRepository<InviteCode> _codeRepository;
    protected readonly IRepository<Order> _orderRepository;
    protected readonly IRepository<Referral> _referralRepository;
    protected readonly IRewardPointService _rewardPointService;
    protected readonly InviteFriendsSettings _settings;
    protected readonly RewardPointsSettings _rewardPointsSettings;

    public InviteService(ICustomerService customerService, ILocalizationService localizationService, IRepository<InviteCode> codeRepository,
        IRepository<Order> orderRepository, IRepository<Referral> referralRepository, IRewardPointService rewardPointService,
        InviteFriendsSettings settings, RewardPointsSettings rewardPointsSettings)
    {
        _customerService = customerService;
        _localizationService = localizationService;
        _codeRepository = codeRepository;
        _orderRepository = orderRepository;
        _referralRepository = referralRepository;
        _rewardPointService = rewardPointService;
        _settings = settings;
        _rewardPointsSettings = rewardPointsSettings;
    }

    public bool IsOn => _settings.Enabled && _settings.Points > 0 && _rewardPointsSettings.Enabled;

    public IQueryable<Referral> Referrals => _referralRepository.Table;

    public Task<string> TextAsync(string key, int languageId = 0)
        => languageId > 0
            ? _localizationService.GetResourceAsync($"{InviteFriendsDefaults.Resources}.{key}", languageId)
            : _localizationService.GetResourceAsync($"{InviteFriendsDefaults.Resources}.{key}");

    public async Task<string> GetCodeAsync(int customerId)
    {
        var saved = await _codeRepository.Table.FirstOrDefaultAsync(row => row.CustomerId == customerId);
        if (saved != null)
            return saved.Code;

        var code = RandomNumberGenerator.GetString(InviteFriendsDefaults.CodeLetters, InviteFriendsDefaults.CodeLength);
        try
        {
            await _codeRepository.InsertAsync(new InviteCode { CustomerId = customerId, Code = code });
            return code;
        }
        catch when (_codeRepository.Table.Any(row => row.CustomerId == customerId))
        {
            //the page was opened twice at the same moment
            return (await _codeRepository.Table.FirstAsync(row => row.CustomerId == customerId)).Code;
        }
    }

    /// <summary>The customer behind a link, or null when there is no such active customer</summary>
    public async Task<Customer> GetInviterAsync(string code)
    {
        if (string.IsNullOrEmpty(code) || code.Length > 20)
            return null;

        var row = await _codeRepository.Table.FirstOrDefaultAsync(saved => saved.Code == code);
        var inviter = row == null ? null : await _customerService.GetCustomerByIdAsync(row.CustomerId);
        return inviter is { Active: true, Deleted: false } ? inviter : null;
    }

    /// <summary>The same mailbox can be written in several ways: capital letters, name+anything, and dots in Gmail</summary>
    public static string Mailbox(string email)
    {
        var parts = (email ?? string.Empty).Trim().ToLowerInvariant().Split('@');
        if (parts.Length != 2)
            return email;
        var name = parts[0].Split('+')[0];
        var isGmail = parts[1] is "gmail.com" or "googlemail.com";
        return $"{(isGmail ? name.Replace(".", "") : name)}@{(isGmail ? "gmail.com" : parts[1])}";
    }

    /// <summary>Remember who invited a customer that has just registered</summary>
    public async Task RegisterAsync(Customer friend, string code, string ownCode)
    {
        if (!IsOn || string.IsNullOrEmpty(code) || code == ownCode)
            return;

        var inviter = await GetInviterAsync(code);
        if (inviter == null || inviter.Id == friend.Id || Mailbox(inviter.Email) == Mailbox(friend.Email))
            return;

        //somebody who already ordered as a guest is not a new customer
        if (await _orderRepository.Table.AnyAsync(order => order.CustomerId == friend.Id)
            || await Referrals.AnyAsync(referral => referral.FriendId == friend.Id))
            return;

        await _referralRepository.InsertAsync(new Referral { InviterId = inviter.Id, FriendId = friend.Id, CreatedOnUtc = DateTime.UtcNow });
    }

    /// <summary>Called whenever an order changes, so it covers the checkout, payment notifications and changes made in the admin area</summary>
    public async Task CheckOrderAsync(Order order)
    {
        var referral = await Referrals.FirstOrDefaultAsync(row => row.FriendId == order.CustomerId);
        if (referral == null)
            return;

        var isUndone = order.Deleted || order.OrderStatus == OrderStatus.Cancelled || order.PaymentStatus is PaymentStatus.Refunded or PaymentStatus.Voided;
        var isPaid = order.PaymentStatus is PaymentStatus.Paid or PaymentStatus.PartiallyRefunded;

        if (referral.StatusId == (int)ReferralStatus.Rewarded && referral.OrderId == order.Id && isUndone)
            await ReverseAsync(referral, order);
        else if (referral.StatusId == (int)ReferralStatus.Waiting && IsOn && !isUndone && isPaid && order.OrderStatus == OrderStatus.Complete)
            await RewardAsync(referral, order);
    }

    /// <summary>Change the status only if nobody else has. Two notifications for one order can arrive together, and only one may move the points.</summary>
    protected virtual async Task<bool> MoveAsync(Referral referral, ReferralStatus from, ReferralStatus to, int? orderId, int points)
        => await Referrals.Where(row => row.Id == referral.Id && row.StatusId == (int)from)
            .Set(row => row.StatusId, (int)to)
            .Set(row => row.OrderId, orderId)
            .Set(row => row.Points, points)
            .UpdateAsync() == 1;

    protected virtual async Task RewardAsync(Referral referral, Order order)
    {
        var inviter = await _customerService.GetCustomerByIdAsync(referral.InviterId);
        if (inviter is not { Active: true, Deleted: false })
            return;

        var points = _settings.Points;
        if (!await MoveAsync(referral, ReferralStatus.Waiting, ReferralStatus.Rewarded, order.Id, points))
            return;

        try
        {
            DateTime? endDate = _rewardPointsSettings.PurchasesPointsValidity > 0 ? DateTime.UtcNow.AddDays(_rewardPointsSettings.PurchasesPointsValidity.Value) : null;
            await _rewardPointService.AddRewardPointsHistoryEntryAsync(inviter, points, order.StoreId,
                string.Format(await TextAsync("History.Earned", inviter.LanguageId ?? 0), order.CustomOrderNumber), endDate: endDate);
        }
        catch
        {
            //the points were not added: wait for the next change of the order
            await MoveAsync(referral, ReferralStatus.Rewarded, ReferralStatus.Waiting, null, 0);
            throw;
        }
    }

    protected virtual async Task ReverseAsync(Referral referral, Order order)
    {
        var inviter = await _customerService.GetCustomerByIdAsync(referral.InviterId);
        if (inviter == null || !await MoveAsync(referral, ReferralStatus.Rewarded, ReferralStatus.Reversed, order.Id, referral.Points))
            return;

        try
        {
            await _rewardPointService.AddRewardPointsHistoryEntryAsync(inviter, -referral.Points, order.StoreId,
                string.Format(await TextAsync("History.Reversed", inviter.LanguageId ?? 0), order.CustomOrderNumber));
        }
        catch
        {
            await MoveAsync(referral, ReferralStatus.Reversed, ReferralStatus.Rewarded, order.Id, referral.Points);
            throw;
        }
    }

    public async Task ForgetAsync(int customerId)
    {
        await _referralRepository.DeleteAsync(row => row.FriendId == customerId || row.InviterId == customerId);
        await _codeRepository.DeleteAsync(row => row.CustomerId == customerId);
    }
}
