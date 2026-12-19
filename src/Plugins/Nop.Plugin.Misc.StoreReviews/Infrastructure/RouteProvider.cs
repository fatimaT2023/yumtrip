using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework;
using Nop.Web.Framework.Mvc.Routing;
using Nop.Web.Infrastructure;

namespace Nop.Plugin.Misc.StoreReviews.Infrastructure;

public class RouteProvider : BaseRouteProvider, IRouteProvider
{
    public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
    {
        var lang = GetLanguageRoutePattern();
        endpointRouteBuilder.MapControllerRoute(StoreReviewsDefaults.PageRoute,
            $"{lang}/reviews", new { controller = "StoreReviewsPublic", action = "Index" });
        endpointRouteBuilder.MapControllerRoute(StoreReviewsDefaults.SendRoute,
            $"{lang}/reviews/send", new { controller = "StoreReviewsPublic", action = "Send" });
        endpointRouteBuilder.MapControllerRoute(StoreReviewsDefaults.HelpfulRoute,
            $"{lang}/reviews/{{id:int}}/helpful", new { controller = "StoreReviewsPublic", action = "Helpful" });
        endpointRouteBuilder.MapControllerRoute(StoreReviewsDefaults.ConfigureRoute,
            "Admin/StoreReviews/Configure", new { controller = "StoreReviews", action = "Configure", area = AreaNames.ADMIN });
        endpointRouteBuilder.MapControllerRoute(StoreReviewsDefaults.ModerateRoute,
            "Admin/StoreReviews/Moderate", new { controller = "StoreReviews", action = "Moderate", area = AreaNames.ADMIN });
    }

    public int Priority => 1;
}
