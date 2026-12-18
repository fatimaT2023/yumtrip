using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework;
using Nop.Web.Framework.Mvc.Routing;
using Nop.Web.Infrastructure;

namespace Nop.Plugin.Widgets.SnackFinder.Infrastructure;

public class RouteProvider : BaseRouteProvider, IRouteProvider
{
    public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
    {
        endpointRouteBuilder.MapControllerRoute(SnackFinderDefaults.PageRoute,
            $"{GetLanguageRoutePattern()}/help-me-choose", new { controller = "SnackFinderPublic", action = "Index" });
        endpointRouteBuilder.MapControllerRoute(SnackFinderDefaults.ConfigureRoute,
            "Admin/SnackFinder/Configure", new { controller = "SnackFinder", action = "Configure", area = AreaNames.ADMIN });
    }

    public int Priority => 1;
}
