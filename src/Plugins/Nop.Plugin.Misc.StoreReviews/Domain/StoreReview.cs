using Nop.Core;

namespace Nop.Plugin.Misc.StoreReviews.Domain;

/// <summary>What a customer says about the store. There is one per customer at most; sending it again replaces it.</summary>
public class StoreReview : BaseEntity
{
    public int CustomerId { get; set; }

    /// <summary>The first name when the review was sent, so that a name changed later is not published without approval</summary>
    public string FirstName { get; set; }

    public int Rating { get; set; }
    public string Body { get; set; }
    public int StatusId { get; set; }

    /// <summary>When this text was sent</summary>
    public DateTime CreatedOnUtc { get; set; }
}

/// <summary>A customer found a review helpful</summary>
public class ReviewLike : BaseEntity
{
    public int ReviewId { get; set; }
    public int CustomerId { get; set; }
}

public enum ReviewStatus
{
    Pending = 0,
    Published = 10,
    Rejected = 20
}
