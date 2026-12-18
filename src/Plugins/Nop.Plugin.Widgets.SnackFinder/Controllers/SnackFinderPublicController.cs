using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Widgets.SnackFinder.Models;
using Nop.Plugin.Widgets.SnackFinder.Services;
using Nop.Web.Controllers;

namespace Nop.Plugin.Widgets.SnackFinder.Controllers;

public class SnackFinderPublicController : BasePublicController
{
    protected readonly SnackFinderService _finder;

    public SnackFinderPublicController(SnackFinderService finder) => _finder = finder;

    public virtual async Task<IActionResult> Index(string taste, int region = 0, int budget = 0, int page = 0)
    {
        var answers = SnackFinderDefaults.Tastes.Contains(taste) ? new FinderAnswers(taste, region, budget, page) : null;
        var results = answers is null ? null : await _finder.FindAsync(answers);

        if (Request.Headers.XRequestedWith == "XMLHttpRequest")
            return answers is null ? BadRequest() : PartialView($"{SnackFinderDefaults.ViewPath}_Results.cshtml", results);

        var model = await _finder.PrepareAsync(answers);
        model.Results = results;
        return View($"{SnackFinderDefaults.ViewPath}Index.cshtml", model);
    }
}
