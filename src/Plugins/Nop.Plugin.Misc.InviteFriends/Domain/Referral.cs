using Nop.Core;

namespace Nop.Plugin.Misc.InviteFriends.Domain;

/// <summary>The code in a customer's personal link</summary>
public class InviteCode : BaseEntity
{
    public int CustomerId { get; set; }
    public string Code { get; set; }
}

/// <summary>A new customer who registered through somebody's link. There is one per new customer at most.</summary>
public class Referral : BaseEntity
{
    public int InviterId { get; set; }
    public int FriendId { get; set; }
    public int StatusId { get; set; }
    public DateTime CreatedOnUtc { get; set; }

    /// <summary>The order that earned the reward</summary>
    public int? OrderId { get; set; }

    /// <summary>Points given, so that the same number is taken back whatever the setting is by then</summary>
    public int Points { get; set; }
}

public enum ReferralStatus
{
    Waiting = 0,
    Rewarded = 10,

    /// <summary>The order was cancelled or refunded. Final: a friend is rewarded once.</summary>
    Reversed = 20
}
