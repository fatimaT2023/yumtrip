using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Http;
using Nop.Plugin.Misc.StoreReviews.Domain;
using Nop.Plugin.Misc.StoreReviews.Models;
using Nop.Plugin.Misc.StoreReviews.Services;
using Nop.Services.Customers;
using Nop.Services.Helpers;
using Nop.Services.Messages;
using Nop.Web.Controllers;

namespace Nop.Plugin.Misc.StoreReviews.Controllers;

[AutoValidateAntiforgeryToken]
public class StoreReviewsPublicController : BasePublicController
{
    protected readonly ICustomerService _customerService;
    protected readonly IDateTimeHelper _dateTimeHelper;
    protected readonly INotificationService _notificationService;
    protected readonly IWorkContext _workContext;
    protected readonly ReviewService _reviewService;
    protected readonly StoreReviewsSettings _settings;

    public StoreReviewsPublicController(ICustomerService customerService, IDateTimeHelper dateTimeHelper, INotificationService notificationService,
        IWorkContext workContext, ReviewService reviewService, StoreReviewsSettings settings)
    {
        _customerService = customerService;
        _dateTimeHelper = dateTimeHelper;
        _notificationService = notificationService;
        _workContext = workContext;
        _reviewService = reviewService;
        _settings = settings;
    }

    protected virtual async Task<(Customer Customer, bool IsGuest)> GetCustomerAsync()
    {
        var customer = await _workContext.GetCurrentCustomerAsync();
        return (customer, !await _customerService.IsRegisteredAsync(customer));
    }

    protected virtual async Task<IActionResult> PageAsync(int stars, string sort, int page, int? rating = null, string body = null, string ratingError = null, string bodyError = null)
    {
        var (customer, isGuest) = await GetCustomerAsync();
        stars = stars is >= 1 and <= 5 ? stars : 0;
        sort = sort == StoreReviewsDefaults.SortHelpful ? sort : null;

        var summary = await _reviewService.GetSummaryAsync();
        var count = stars > 0 ? summary.ByStars[stars] : summary.Count;
        var pages = Math.Max(1, (count + StoreReviewsDefaults.PageSize - 1) / StoreReviewsDefaults.PageSize);
        page = Math.Clamp(page, 1, pages);

        var reviews = new List<ReviewModel>();
        if (count > 0)
            foreach (var review in await _reviewService.GetPageAsync(stars, sort != null, page, customer.Id))
                reviews.Add(review with { Date = await _dateTimeHelper.ConvertToUserTimeAsync(review.Date, DateTimeKind.Utc) });

        var mine = isGuest ? null : await _reviewService.GetByCustomerAsync(customer.Id);
        return View($"{StoreReviewsDefaults.ViewPath}Index.cshtml", new ReviewsPageModel
        {
            Summary = summary,
            Reviews = reviews,
            Stars = stars,
            Sort = sort,
            Page = page,
            Pages = pages,
            IsGuest = isGuest,
            Mine = mine == null ? null : new((ReviewStatus)mine.StatusId, mine.Rating, mine.Body),
            Rating = rating ?? mine?.Rating ?? 0,
            Body = body ?? mine?.Body,
            RatingError = ratingError,
            BodyError = bodyError
        });
    }

    [HttpGet]
    public virtual async Task<IActionResult> Index(int stars = 0, string sort = null, int page = 1)
        => _settings.Enabled ? await PageAsync(stars, sort, page) : RedirectToRoute(NopRouteNames.General.HOMEPAGE);

    //somebody who opens the address of the form
    [HttpGet, ActionName("Send")]
    public virtual IActionResult SendAddress() => RedirectToRoute(StoreReviewsDefaults.PageRoute);

    [HttpPost]
    public virtual async Task<IActionResult> Send(int rating, string body)
    {
        if (!_settings.Enabled)
            return RedirectToRoute(NopRouteNames.General.HOMEPAGE);
        var (customer, isGuest) = await GetCustomerAsync();
        if (isGuest)
            return RedirectToRoute(NopRouteNames.General.LOGIN, new { returnUrl = Url.RouteUrl(StoreReviewsDefaults.PageRoute) });

        body = ReviewService.Clean(body);
        var ratingError = rating is < 1 or > 5 ? await _reviewService.TextAsync("Error.Rating") : null;
        var bodyError = body.Length < StoreReviewsDefaults.MinLength ? string.Format(await _reviewService.TextAsync("Error.Short"), StoreReviewsDefaults.MinLength)
            : body.Length > StoreReviewsDefaults.MaxLength ? string.Format(await _reviewService.TextAsync("Error.Long"), StoreReviewsDefaults.MaxLength)
            : null;
        if (ratingError != null || bodyError != null)
            return await PageAsync(0, null, 1, rating, body, ratingError, bodyError);

        await _reviewService.SaveAsync(customer, rating, body);
        _notificationService.SuccessNotification(await _reviewService.TextAsync("Sent"));
        return RedirectToRoute(StoreReviewsDefaults.PageRoute);
    }

    /// <summary>Adds or takes back a like. reviews.js asks for JSON; without scripts the form comes back to the same list.</summary>
    [HttpPost]
    public virtual async Task<IActionResult> Helpful(int id, bool on, int stars = 0, string sort = null, int page = 1)
    {
        if (!_settings.Enabled)
            return NotFound();

        var isAjax = Request.Headers.XRequestedWith == "XMLHttpRequest";
        var back = new ReviewsPageModel { Stars = stars is >= 1 and <= 5 ? stars : 0, Sort = sort }.Query(page: page);
        var (customer, isGuest) = await GetCustomerAsync();
        if (isGuest)
            return isAjax
                ? StatusCode(StatusCodes.Status401Unauthorized, new { error = await _reviewService.TextAsync("Failed.Login") })
                : RedirectToRoute(NopRouteNames.General.LOGIN, new { returnUrl = Url.RouteUrl(StoreReviewsDefaults.PageRoute, back) });

        var (result, count) = await _reviewService.LikeAsync(id, customer.Id, on);
        var error = result switch
        {
            LikeResult.OwnReview => await _reviewService.TextAsync("Failed.Own"),
            LikeResult.NotFound => await _reviewService.TextAsync("Failed.Gone"),
            _ => null
        };
        if (isAjax)
            return error == null
                ? Json(new { on, count })
                : StatusCode(result == LikeResult.OwnReview ? StatusCodes.Status403Forbidden : StatusCodes.Status404NotFound, new { error });

        if (error != null)
            _notificationService.ErrorNotification(error);
        return RedirectToRoute(StoreReviewsDefaults.PageRoute, back, $"review-{id}");
    }
}
