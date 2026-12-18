using Nop.Web.Models.Catalog;

namespace Nop.Plugin.Widgets.SnackFinder.Models;

public record FinderOption(string Value, string Text);

public record FinderAnswers(string Taste, int Region, int Budget, int Page);

public class FinderModel
{
    public IList<FinderOption> Tastes { get; set; } = [];
    public IList<FinderOption> Regions { get; set; } = [];
    public IList<FinderOption> Budgets { get; set; } = [];
    public FinderAnswers Answers { get; set; }
    public ResultsModel Results { get; set; }
}

public class ResultsModel
{
    public IList<ProductOverviewModel> Products { get; set; } = [];
    public bool IsExact { get; set; }
    public int NextPage { get; set; }
    public bool HasMore { get; set; }
}

public class ConfigurationModel
{
    public decimal LowBudget { get; set; }
    public decimal MiddleBudget { get; set; }
    public List<ProductTasteModel> Products { get; set; } = [];
}

public class ProductTasteModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Sku { get; set; }
    public string Taste { get; set; }
}
