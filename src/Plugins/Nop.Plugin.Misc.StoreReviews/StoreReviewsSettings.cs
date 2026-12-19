using Nop.Core.Configuration;

namespace Nop.Plugin.Misc.StoreReviews;

/// <summary>The theme shows the links to the page only while this is on (storereviewssettings.enabled)</summary>
public class StoreReviewsSettings : ISettings
{
    public bool Enabled { get; set; }
}
