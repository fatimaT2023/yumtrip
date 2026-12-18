using Nop.Core.Configuration;

namespace Nop.Plugin.Widgets.SnackFinder;

public class SnackFinderSettings : ISettings
{
    /// <summary>Taste of each product, as "productId:taste" pairs separated by commas</summary>
    public string Tastes { get; set; }

    /// <summary>First budget limit, in the primary store currency</summary>
    public decimal LowBudget { get; set; }

    /// <summary>Second budget limit, in the primary store currency</summary>
    public decimal MiddleBudget { get; set; }
}
