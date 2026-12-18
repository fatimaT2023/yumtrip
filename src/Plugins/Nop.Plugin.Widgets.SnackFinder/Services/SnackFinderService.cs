using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Plugin.Widgets.SnackFinder.Models;
using Nop.Services.Catalog;
using Nop.Services.Directory;
using Nop.Services.Localization;
using Nop.Web.Factories;

namespace Nop.Plugin.Widgets.SnackFinder.Services;

/// <summary>Builds the three questions and finds the products that match the answers</summary>
public class SnackFinderService
{
    protected readonly ICategoryService _categoryService;
    protected readonly ICurrencyService _currencyService;
    protected readonly ILocalizationService _localizationService;
    protected readonly IPriceFormatter _priceFormatter;
    protected readonly IProductModelFactory _productModelFactory;
    protected readonly IProductService _productService;
    protected readonly IStoreContext _storeContext;
    protected readonly IWorkContext _workContext;
    protected readonly SnackFinderSettings _settings;

    public SnackFinderService(ICategoryService categoryService, ICurrencyService currencyService,
        ILocalizationService localizationService, IPriceFormatter priceFormatter, IProductModelFactory productModelFactory,
        IProductService productService, IStoreContext storeContext, IWorkContext workContext, SnackFinderSettings settings)
    {
        _categoryService = categoryService;
        _currencyService = currencyService;
        _localizationService = localizationService;
        _priceFormatter = priceFormatter;
        _productModelFactory = productModelFactory;
        _productService = productService;
        _storeContext = storeContext;
        _workContext = workContext;
        _settings = settings;
    }

    public static Dictionary<int, string> ReadTastes(string value)
    {
        var tastes = new Dictionary<int, string>();
        foreach (var pair in (value ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = pair.Split(':');
            if (parts.Length == 2 && int.TryParse(parts[0], out var id) && SnackFinderDefaults.Tastes.Contains(parts[1]))
                tastes[id] = parts[1];
        }
        return tastes;
    }

    public static string WriteTastes(IDictionary<int, string> tastes)
        => string.Join(',', tastes.Where(t => SnackFinderDefaults.Tastes.Contains(t.Value)).Select(t => $"{t.Key}:{t.Value}"));

    /// <summary>Budget limits in the customer's currency, rounded to the nearest half so they read well</summary>
    protected virtual async Task<decimal[]> GetLimitsAsync()
    {
        var currency = await _workContext.GetWorkingCurrencyAsync();
        async Task<decimal> limitAsync(decimal amount)
            => Math.Max(.5M, Math.Round(await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(amount, currency) * 2, MidpointRounding.AwayFromZero) / 2);

        return [await limitAsync(_settings.LowBudget), await limitAsync(_settings.MiddleBudget)];
    }

    public virtual async Task<FinderModel> PrepareAsync(FinderAnswers answers)
    {
        Task<string> textAsync(string key) => _localizationService.GetResourceAsync($"{SnackFinderDefaults.Resources}.{key}");

        var model = new FinderModel { Answers = answers };
        foreach (var taste in SnackFinderDefaults.Tastes)
            model.Tastes.Add(new(taste, await textAsync($"Taste.{taste}")));

        //the list already leaves out categories the customer isn't allowed to see
        model.Regions.Add(new("0", await textAsync("Region.Any")));
        foreach (var region in await _categoryService.GetAllCategoriesByParentCategoryIdAsync(0))
            model.Regions.Add(new(region.Id.ToString(), await _localizationService.GetLocalizedAsync(region, c => c.Name)));

        model.Budgets.Add(new("0", await textAsync("Budget.Any")));
        var limits = await GetLimitsAsync();
        for (var i = 0; i < limits.Length; i++)
            if (i == 0 || limits[i] > limits[i - 1])
                model.Budgets.Add(new((i + 1).ToString(), string.Format(await textAsync("Budget.UpTo"), await _priceFormatter.FormatPriceAsync(limits[i], true, false))));

        return model;
    }

    public virtual async Task<ResultsModel> FindAsync(FinderAnswers answers)
    {
        var tastes = ReadTastes(_settings.Tastes);
        var store = await _storeContext.GetCurrentStoreAsync();
        var currency = await _workContext.GetWorkingCurrencyAsync();
        var limits = await GetLimitsAsync();
        var limit = answers.Budget >= 1 && answers.Budget <= limits.Length ? limits[answers.Budget - 1] : (decimal?)null;

        async Task<List<Product>> matchAsync(int region, decimal? max)
        {
            var found = new List<Product>();
            var products = await _productService.SearchProductsAsync(categoryIds: region > 0 ? [region] : null, storeId: store.Id, visibleIndividuallyOnly: true);
            foreach (var product in products.Where(p => tastes.GetValueOrDefault(p.Id) == answers.Taste))
                if (max is null || await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(product.Price, currency) <= max)
                    found.Add(product);
            return found;
        }

        //the taste always stays; the region goes first, then the budget
        var matches = await matchAsync(answers.Region, limit);
        var exact = matches.Count > 0;
        if (!exact && answers.Region > 0)
            matches = await matchAsync(0, limit);
        if (matches.Count == 0 && limit is not null)
            matches = await matchAsync(answers.Region, null);
        if (matches.Count == 0)
            matches = await matchAsync(0, null);

        var pages = (int)Math.Ceiling(matches.Count / (double)SnackFinderDefaults.PageSize);
        var page = pages == 0 ? 0 : Math.Max(answers.Page, 0) % pages;
        var shown = matches.Skip(page * SnackFinderDefaults.PageSize).Take(SnackFinderDefaults.PageSize);
        var cards = await _productModelFactory.PrepareProductOverviewModelsAsync(shown);

        return new()
        {
            IsExact = exact,
            HasMore = pages > 1,
            NextPage = pages == 0 ? 0 : (page + 1) % pages,
            //one picture for each card: the sliding gallery needs a script that a partial update doesn't run
            Products = cards.Select(c => c with { PictureModels = c.PictureModels.Take(1).ToList() }).ToList()
        };
    }
}
