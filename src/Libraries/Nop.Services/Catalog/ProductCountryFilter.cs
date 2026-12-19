using System.Linq.Expressions;
using Nop.Core.Domain.Catalog;

namespace Nop.Services.Catalog;

/// <summary>
/// Country references explicitly present in the original product name or short description.
/// These describe the snack, not a certified manufacturing origin. Generic regional copy
/// (for example "imported from Europe") must never assign a country.
/// </summary>
public static class ProductCountryFilter
{
    private static readonly Dictionary<string, string[]> Terms = new(StringComparer.OrdinalIgnoreCase)
    {
        ["gb"] = ["united kingdom", "uk", "british", "scottish", "english"],
        ["it"] = ["italy", "italian"],
        ["de"] = ["germany", "german"],
        ["jp"] = ["japan", "japanese"],
        ["kr"] = ["south korea", "korea", "korean"],
        ["th"] = ["thailand", "thai"],
        ["us"] = ["united states", "usa", "american"],
        ["mx"] = ["mexico", "mexican"],
        ["ca"] = ["canada", "canadian"],
        ["jo"] = ["jordan", "jordanian"],
        ["sa"] = ["saudi arabia", "saudi"],
        ["tr"] = ["turkey", "turkish"]
    };

    public static bool IsSupported(string countryCode) => countryCode != null && Terms.ContainsKey(countryCode.Trim());

    public static Expression<Func<Product, bool>> Predicate(string countryCode)
    {
        if (string.IsNullOrWhiteSpace(countryCode))
            return product => true;
        if (!Terms.TryGetValue(countryCode.Trim(), out var terms))
            return product => false;

        // Build a parameterized expression that stays in SQL, before sorting and pagination.
        var product = Expression.Parameter(typeof(Product), "product");
        Expression body = Expression.Constant(false);
        foreach (var property in new[] { nameof(Product.Name), nameof(Product.ShortDescription) })
        {
            Expression text = Expression.Coalesce(Expression.Property(product, property), Expression.Constant(""));
            text = Expression.Call(text, nameof(string.ToLower), Type.EmptyTypes);
            foreach (var punctuation in new[] { ".", ",", ":", ";", "!", "?", "-", "(", ")", "\r", "\n" })
                text = Expression.Call(text, nameof(string.Replace), Type.EmptyTypes, Expression.Constant(punctuation), Expression.Constant(" "));
            text = Expression.Call(typeof(string).GetMethod(nameof(string.Concat), [typeof(string), typeof(string), typeof(string)])!,
                Expression.Constant(" "), text, Expression.Constant(" "));
            foreach (var term in terms)
                body = Expression.OrElse(body, Expression.Call(text, nameof(string.Contains), Type.EmptyTypes, Expression.Constant($" {term} ")));
        }
        return Expression.Lambda<Func<Product, bool>>(body, product);
    }
}
