using Nop.Plugin.Misc.InviteFriends.Domain;

namespace Nop.Plugin.Misc.InviteFriends.Models;

/// <summary>What a customer sees. It has nothing that identifies a friend.</summary>
public record InvitePageModel
{
    public string Link { get; init; }
    public int Points { get; init; }
    public string Worth { get; init; }
    public int ValidDays { get; init; }
    public int Joined { get; init; }
    public int Rewarded { get; init; }
    public int Earned { get; init; }
    public IList<InviteModel> Invites { get; init; } = [];
}

public record InviteModel(int Number, string Date, ReferralStatus Status, int Points);

public record ConfigurationModel
{
    public bool Enabled { get; init; }
    public int Points { get; init; }
    public string Worth { get; init; }
    public bool RewardPointsOn { get; init; }
    public IList<AdminReferralModel> Referrals { get; init; } = [];
}

public record AdminReferralModel(int InviterId, string Inviter, int FriendId, string Friend, string Date, ReferralStatus Status, int Points, int? OrderId, string OrderNumber);
