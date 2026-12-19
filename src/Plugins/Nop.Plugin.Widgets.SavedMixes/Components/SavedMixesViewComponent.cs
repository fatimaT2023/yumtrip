using Microsoft.AspNetCore.Mvc;
using Nop.Web.Framework.Components;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.Widgets.SavedMixes.Components;

/// <summary>The "Save my mix" button on the cart page, and the script that puts it beside a bundle and the snack finder's suggestions</summary>
public class SavedMixesViewComponent : NopViewComponent
{
    public IViewComponentResult Invoke(string widgetZone, object additionalData)
        => View(SavedMixesDefaults.ViewPath + (widgetZone == PublicWidgetZones.OrderSummaryContentDeals ? "_CartButton.cshtml" : "_Links.cshtml"));
}
