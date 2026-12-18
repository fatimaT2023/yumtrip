using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Widgets.SnackFinder.Services;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.Widgets.SnackFinder.Components;

public class SnackFinderViewComponent : NopViewComponent
{
    protected readonly SnackFinderService _finder;

    public SnackFinderViewComponent(SnackFinderService finder) => _finder = finder;

    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData)
        => View($"{SnackFinderDefaults.ViewPath}_Finder.cshtml", await _finder.PrepareAsync(null));
}
