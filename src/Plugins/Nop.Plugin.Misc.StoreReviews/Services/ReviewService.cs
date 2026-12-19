using System.Text;
using LinqToDB;
using LinqToDB.Async;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Data;
using Nop.Plugin.Misc.StoreReviews.Domain;
using Nop.Plugin.Misc.StoreReviews.Models;
using Nop.Services.Localization;

namespace Nop.Plugin.Misc.StoreReviews.Services;

public enum LikeResult { Done, OwnReview, NotFound }

public class ReviewService
{
    protected readonly ILocalizationService _localizationService;
    protected readonly IRepository<Customer> _customerRepository;
    protected readonly IRepository<Order> _orderRepository;
    protected readonly IRepository<ReviewLike> _likeRepository;
    protected readonly IRepository<StoreReview> _reviewRepository;

    public ReviewService(ILocalizationService localizationService, IRepository<Customer> customerRepository, IRepository<Order> orderRepository,
        IRepository<ReviewLike> likeRepository, IRepository<StoreReview> reviewRepository)
    {
        _localizationService = localizationService;
        _customerRepository = customerRepository;
        _orderRepository = orderRepository;
        _likeRepository = likeRepository;
        _reviewRepository = reviewRepository;
    }

    public Task<string> TextAsync(string key) => _localizationService.GetResourceAsync($"{StoreReviewsDefaults.Resources}.{key}");

    //reviews of deleted accounts disappear with them
    protected IQueryable<StoreReview> Existing => from review in _reviewRepository.Table
        join customer in _customerRepository.Table on review.CustomerId equals customer.Id
        where !customer.Deleted
        select review;

    protected IQueryable<StoreReview> Published => Existing.Where(review => review.StatusId == (int)ReviewStatus.Published);

    /// <summary>Trims, and drops invisible characters: control characters, and marks that turn the text direction of whatever follows</summary>
    public static string Clean(string text)
    {
        var clean = new StringBuilder();
        foreach (var letter in (text ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n'))
            if (letter == '\n' || !(char.IsControl(letter) || letter is >= '\u202A' and <= '\u202E' or >= '\u2066' and <= '\u2069'))
                clean.Append(letter);
        return clean.ToString().Trim();
    }

    public static string CleanName(string name)
    {
        const int max = StoreReviewsDefaults.NameLength;
        name = string.Join(' ', Clean(name).Split((char[])null, StringSplitOptions.RemoveEmptyEntries));
        return name.Length <= max ? name : name[..(char.IsHighSurrogate(name[max - 1]) ? max - 1 : max)].Trim();
    }

    public async Task<SummaryModel> GetSummaryAsync()
    {
        var counts = (await Published.GroupBy(review => review.Rating).Select(group => new { Stars = group.Key, Count = group.Count() }).ToListAsync())
            .ToDictionary(group => group.Stars, group => group.Count);
        var count = counts.Values.Sum();
        var average = count == 0 ? 0 : counts.Sum(group => (decimal)group.Key * group.Value) / count;
        return new(count, average, Enumerable.Range(1, 5).ToDictionary(stars => stars, stars => counts.GetValueOrDefault(stars)));
    }

    public async Task<List<ReviewModel>> GetPageAsync(int stars, bool helpfulFirst, int page, int customerId)
    {
        var query = stars > 0 ? Published.Where(review => review.Rating == stars) : Published;
        var ordered = helpfulFirst
            ? query.OrderByDescending(review => _likeRepository.Table.Count(like => like.ReviewId == review.Id)).ThenByDescending(review => review.CreatedOnUtc)
            : query.OrderByDescending(review => review.CreatedOnUtc);
        var reviews = await ordered.ThenByDescending(review => review.Id)
            .Skip((page - 1) * StoreReviewsDefaults.PageSize).Take(StoreReviewsDefaults.PageSize).ToListAsync();

        var ids = reviews.Select(review => review.Id).ToArray();
        var likes = (await _likeRepository.Table.Where(like => ids.Contains(like.ReviewId))
            .GroupBy(like => like.ReviewId).Select(group => new { Id = group.Key, Count = group.Count() }).ToListAsync())
            .ToDictionary(group => group.Id, group => group.Count);
        var liked = (await _likeRepository.Table.Where(like => ids.Contains(like.ReviewId) && like.CustomerId == customerId)
            .Select(like => like.ReviewId).ToListAsync()).ToHashSet();
        var buyers = await GetBuyersAsync(reviews.Select(review => review.CustomerId));

        return reviews.Select(review => new ReviewModel(review.Id, review.FirstName, review.Rating, review.Body, review.CreatedOnUtc,
            buyers.Contains(review.CustomerId), likes.GetValueOrDefault(review.Id), liked.Contains(review.Id), review.CustomerId == customerId)).ToList();
    }

    /// <summary>Those of the customers who have a paid order that was not cancelled, deleted or fully refunded. Asked every time, so a refund removes the badge.</summary>
    public async Task<HashSet<int>> GetBuyersAsync(IEnumerable<int> customerIds)
    {
        var ids = customerIds.Distinct().ToArray();
        return (await _orderRepository.Table
            .Where(order => ids.Contains(order.CustomerId) && !order.Deleted && order.OrderStatusId != (int)OrderStatus.Cancelled
                && (order.PaymentStatusId == (int)PaymentStatus.Paid || order.PaymentStatusId == (int)PaymentStatus.PartiallyRefunded))
            .Select(order => order.CustomerId).Distinct().ToListAsync()).ToHashSet();
    }

    public Task<StoreReview> GetByCustomerAsync(int customerId) => _reviewRepository.Table.FirstOrDefaultAsync(review => review.CustomerId == customerId);

    /// <summary>Saves the customer's review and sends it for approval, also when an earlier one was already published</summary>
    public async Task SaveAsync(Customer customer, int rating, string body)
    {
        var name = CleanName(customer.FirstName);
        if (await ReplaceAsync(customer.Id, name, rating, body))
            return;
        try
        {
            await _reviewRepository.InsertAsync(new StoreReview
            {
                CustomerId = customer.Id,
                FirstName = name,
                Rating = rating,
                Body = body,
                StatusId = (int)ReviewStatus.Pending,
                CreatedOnUtc = DateTime.UtcNow
            });
        }
        catch when (_reviewRepository.Table.Any(review => review.CustomerId == customer.Id))
        {
            //the form was sent twice at the same moment
            await ReplaceAsync(customer.Id, name, rating, body);
        }
    }

    protected virtual async Task<bool> ReplaceAsync(int customerId, string name, int rating, string body)
        => await _reviewRepository.Table.Where(review => review.CustomerId == customerId)
            .Set(review => review.FirstName, name)
            .Set(review => review.Rating, rating)
            .Set(review => review.Body, body)
            .Set(review => review.StatusId, (int)ReviewStatus.Pending)
            .Set(review => review.CreatedOnUtc, DateTime.UtcNow)
            .UpdateAsync() > 0;

    /// <summary>Sets the customer's like to what was asked, so that repeating a request changes nothing</summary>
    public async Task<(LikeResult Result, int Count)> LikeAsync(int reviewId, int customerId, bool on)
    {
        var review = await Published.FirstOrDefaultAsync(row => row.Id == reviewId);
        if (review == null)
            return (LikeResult.NotFound, 0);
        if (review.CustomerId == customerId)
            return (LikeResult.OwnReview, 0);

        if (!on)
            await _likeRepository.DeleteAsync(like => like.ReviewId == reviewId && like.CustomerId == customerId);
        else if (!await _likeRepository.Table.AnyAsync(like => like.ReviewId == reviewId && like.CustomerId == customerId))
            try
            {
                await _likeRepository.InsertAsync(new ReviewLike { ReviewId = reviewId, CustomerId = customerId });
            }
            catch when (_likeRepository.Table.Any(like => like.ReviewId == reviewId && like.CustomerId == customerId))
            {
                //pressed twice at the same moment: the first one counts
            }

        return (LikeResult.Done, await _likeRepository.Table.CountAsync(like => like.ReviewId == reviewId));
    }

    public async Task<Dictionary<ReviewStatus, int>> CountByStatusAsync()
    {
        var counts = (await Existing.GroupBy(review => review.StatusId).Select(group => new { Status = group.Key, Count = group.Count() }).ToListAsync())
            .ToDictionary(group => (ReviewStatus)group.Status, group => group.Count);
        return Enum.GetValues<ReviewStatus>().ToDictionary(status => status, status => counts.GetValueOrDefault(status));
    }

    public Task<int> CountPendingAsync() => Existing.CountAsync(review => review.StatusId == (int)ReviewStatus.Pending);

    /// <summary>For the admin: the longest waiting first, otherwise the newest first</summary>
    public Task<List<StoreReview>> GetByStatusAsync(ReviewStatus status, int page)
    {
        var query = Existing.Where(review => review.StatusId == (int)status);
        var ordered = status == ReviewStatus.Pending ? query.OrderBy(review => review.CreatedOnUtc) : query.OrderByDescending(review => review.CreatedOnUtc);
        return ordered.ThenBy(review => review.Id).Skip((page - 1) * StoreReviewsDefaults.AdminPageSize).Take(StoreReviewsDefaults.AdminPageSize).ToListAsync();
    }

    /// <summary>Only the text that the admin has read can be published: nothing happens when the customer sent another one since</summary>
    public async Task<bool> ModerateAsync(int id, long version, ReviewStatus status)
    {
        if (version < DateTime.MinValue.Ticks || version > DateTime.MaxValue.Ticks)
            return false;
        var sent = new DateTime(version, DateTimeKind.Utc);
        return await _reviewRepository.Table.Where(review => review.Id == id && review.CreatedOnUtc == sent)
            .Set(review => review.StatusId, (int)status).UpdateAsync() == 1;
    }

    public async Task ForgetAsync(int customerId)
    {
        await _likeRepository.DeleteAsync(like => like.CustomerId == customerId);
        await _reviewRepository.DeleteAsync(review => review.CustomerId == customerId);
    }
}
