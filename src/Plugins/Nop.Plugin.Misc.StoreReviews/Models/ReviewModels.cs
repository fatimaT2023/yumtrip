using Nop.Plugin.Misc.StoreReviews.Domain;

namespace Nop.Plugin.Misc.StoreReviews.Models;

/// <summary>The numbers on top of the page, always of every published review</summary>
public record SummaryModel(int Count, decimal Average, IReadOnlyDictionary<int, int> ByStars);

/// <summary>A published review. Nothing here but the first name says who wrote it.</summary>
public record ReviewModel(int Id, string Name, int Rating, string Body, DateTime Date, bool IsVerified, int Likes, bool IsLiked, bool IsMine);

public record MyReviewModel(ReviewStatus Status, int Rating, string Body);

public record ReviewsPageModel
{
    public SummaryModel Summary { get; init; }
    public IList<ReviewModel> Reviews { get; init; } = [];
    public int Stars { get; init; }
    public string Sort { get; init; }
    public int Page { get; init; }
    public int Pages { get; init; }
    public bool IsGuest { get; init; }

    /// <summary>What the customer has already sent, if anything</summary>
    public MyReviewModel Mine { get; init; }

    //the form
    public int Rating { get; init; }
    public string Body { get; init; }
    public string RatingError { get; init; }
    public string BodyError { get; init; }
    public bool HasErrors => RatingError != null || BodyError != null;

    /// <summary>Address values that keep the chosen filter, order and page. Defaults are left out.</summary>
    public object Query(int? stars = null, string sort = null, int page = 1)
    {
        var (s, o) = (stars ?? Stars, sort ?? Sort);
        return new { stars = s > 0 ? s : (int?)null, sort = o == StoreReviewsDefaults.SortHelpful ? o : null, page = page > 1 ? page : (int?)null };
    }
}

public record AdminReviewModel(int Id, int CustomerId, string Email, string Name, int Rating, string Body, string Date, long Version, bool IsVerified);

public record ModerationModel
{
    public ReviewStatus Status { get; init; }
    public IReadOnlyDictionary<ReviewStatus, int> Counts { get; init; }
    public IList<AdminReviewModel> Reviews { get; init; } = [];
    public int Page { get; init; }
    public int Pages { get; init; }
}
