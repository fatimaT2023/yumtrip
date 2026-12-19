using Nop.Core.Domain.Gdpr;
using Nop.Services.Events;
using Nop.Services.Plugins;
using Nop.Services.Security;
using Nop.Web.Framework.Events;
using Nop.Web.Framework.Menu;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.Misc.StoreReviews.Services;

/// <summary>Admin menu: Catalog > Store reviews, with the number that waits</summary>
public class AdminMenuConsumer : BaseAdminMenuCreatedEventConsumer
{
    protected readonly INopUrlHelper _nopUrlHelper;
    protected readonly ReviewService _reviewService;

    public AdminMenuConsumer(INopUrlHelper nopUrlHelper, IPluginManager<IPlugin> pluginManager, ReviewService reviewService) : base(pluginManager)
    {
        _nopUrlHelper = nopUrlHelper;
        _reviewService = reviewService;
    }

    protected override async Task<AdminMenuItem> GetAdminMenuItemAsync(IPlugin plugin)
    {
        var waiting = await _reviewService.CountPendingAsync();
        return new()
        {
            SystemName = StoreReviewsDefaults.SystemName,
            Title = await _reviewService.TextAsync("Admin.Menu") + (waiting > 0 ? $" ({waiting})" : string.Empty),
            IconClass = "far fa-dot-circle",
            Url = _nopUrlHelper.RouteUrl(StoreReviewsDefaults.ConfigureRoute),
            PermissionNames = [StandardPermission.Catalog.PRODUCT_REVIEWS_VIEW]
        };
    }

    protected override string PluginSystemName => StoreReviewsDefaults.SystemName;
    protected override MenuItemInsertType InsertType => MenuItemInsertType.After;
    protected override string AfterMenuSystemName => "Product reviews";
}

public class CustomerDeletedConsumer : IConsumer<CustomerPermanentlyDeleted>
{
    protected readonly ReviewService _reviewService;

    public CustomerDeletedConsumer(ReviewService reviewService) => _reviewService = reviewService;

    public Task HandleEventAsync(CustomerPermanentlyDeleted eventMessage) => _reviewService.ForgetAsync(eventMessage.CustomerId);
}
