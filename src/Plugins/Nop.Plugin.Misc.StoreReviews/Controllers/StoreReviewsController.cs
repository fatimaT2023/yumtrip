using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Misc.StoreReviews.Domain;
using Nop.Plugin.Misc.StoreReviews.Models;
using Nop.Plugin.Misc.StoreReviews.Services;
using Nop.Services.Customers;
using Nop.Services.Helpers;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Misc.StoreReviews.Controllers;

[AuthorizeAdmin]
[Area(AreaNames.ADMIN)]
[AutoValidateAntiforgeryToken]
public class StoreReviewsController : BasePluginController
{
    protected readonly ICustomerService _customerService;
    protected readonly IDateTimeHelper _dateTimeHelper;
    protected readonly INotificationService _notificationService;
    protected readonly ReviewService _reviewService;

    public StoreReviewsController(ICustomerService customerService, IDateTimeHelper dateTimeHelper, INotificationService notificationService, ReviewService reviewService)
    {
        _customerService = customerService;
        _dateTimeHelper = dateTimeHelper;
        _notificationService = notificationService;
        _reviewService = reviewService;
    }

    [HttpGet]
    [CheckPermission(StandardPermission.Catalog.PRODUCT_REVIEWS_VIEW)]
    public virtual async Task<IActionResult> Configure(ReviewStatus status = ReviewStatus.Pending, int page = 1)
    {
        if (!Enum.IsDefined(status))
            status = ReviewStatus.Pending;
        var counts = await _reviewService.CountByStatusAsync();
        var pages = Math.Max(1, (counts[status] + StoreReviewsDefaults.AdminPageSize - 1) / StoreReviewsDefaults.AdminPageSize);
        page = Math.Clamp(page, 1, pages);

        var reviews = await _reviewService.GetByStatusAsync(status, page);
        var buyers = await _reviewService.GetBuyersAsync(reviews.Select(review => review.CustomerId));
        var models = new List<AdminReviewModel>();
        foreach (var review in reviews)
            models.Add(new(review.Id, review.CustomerId, (await _customerService.GetCustomerByIdAsync(review.CustomerId))?.Email, review.FirstName, review.Rating, review.Body,
                (await _dateTimeHelper.ConvertToUserTimeAsync(review.CreatedOnUtc, DateTimeKind.Utc)).ToString("g"), review.CreatedOnUtc.Ticks, buyers.Contains(review.CustomerId)));

        return View($"{StoreReviewsDefaults.ViewPath}Configure.cshtml", new ModerationModel { Status = status, Counts = counts, Reviews = models, Page = page, Pages = pages });
    }

    [HttpPost]
    [CheckPermission(StandardPermission.Catalog.PRODUCT_REVIEWS_CREATE_EDIT_DELETE)]
    public virtual async Task<IActionResult> Moderate(int id, long version, bool approve, ReviewStatus from)
    {
        if (await _reviewService.ModerateAsync(id, version, approve ? ReviewStatus.Published : ReviewStatus.Rejected))
            _notificationService.SuccessNotification(await _reviewService.TextAsync("Admin.Done"));
        else
            _notificationService.ErrorNotification(await _reviewService.TextAsync("Admin.Changed"));
        return RedirectToRoute(StoreReviewsDefaults.ConfigureRoute, new { status = from });
    }
}
