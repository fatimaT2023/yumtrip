using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routing;
using Nop.Web.Infrastructure;

namespace Nop.Plugin.Widgets.SavedMixes.Infrastructure;

public class RouteProvider : BaseRouteProvider, IRouteProvider
{
    public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
    {
        void map(string action, string path) => endpointRouteBuilder.MapControllerRoute(SavedMixesDefaults.Route + action,
            $"{GetLanguageRoutePattern()}/my-mixes{path}", new { controller = "SavedMixes", action });

        map("List", "");
        map("New", "/new");
        map("Edit", "/{id:int}");
        map("Save", "/save");
        map("Cart", "/cart");
        map("Delete", "/delete");
        map("Find", "/find");
        map("Total", "/total");
    }

    public int Priority => 1;
}
