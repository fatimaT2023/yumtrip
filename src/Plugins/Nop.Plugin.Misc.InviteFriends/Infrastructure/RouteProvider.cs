using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework;
using Nop.Web.Framework.Mvc.Routing;
using Nop.Web.Infrastructure;

namespace Nop.Plugin.Misc.InviteFriends.Infrastructure;

public class RouteProvider : BaseRouteProvider, IRouteProvider
{
    public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
    {
        endpointRouteBuilder.MapControllerRoute(InviteFriendsDefaults.PageRoute,
            $"{GetLanguageRoutePattern()}/invite-friends", new { controller = "InviteFriendsPublic", action = "Index" });
        endpointRouteBuilder.MapControllerRoute(InviteFriendsDefaults.LinkRoute,
            $"{GetLanguageRoutePattern()}/invite/{{code}}", new { controller = "InviteFriendsPublic", action = "Open" });
        endpointRouteBuilder.MapControllerRoute(InviteFriendsDefaults.ConfigureRoute,
            "Admin/InviteFriends/Configure", new { controller = "InviteFriends", action = "Configure", area = AreaNames.ADMIN });
    }

    public int Priority => 1;
}
