using Nop.Core.Configuration;

namespace Nop.Plugin.Misc.InviteFriends;

public class InviteFriendsSettings : ISettings
{
    public bool Enabled { get; set; }

    /// <summary>Reward points for one invited friend</summary>
    public int Points { get; set; }
}
