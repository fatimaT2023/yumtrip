using Nop.Core.Domain.Catalog;
using Nop.Services.Catalog;
using NUnit.Framework;
using LinqToDB;
using LinqToDB.Data;
using LinqToDB.DataProvider.SQLite;

namespace Nop.Tests.Nop.Services.Tests.Catalog;

[TestFixture]
public class ProductCountryFilterTests
{
    [TestCase("it", "Hazelnut wafers", "Crispy Italian wafers.", true)]
    [TestCase("GB", "Scottish Butter Shortbread", null, true)]
    [TestCase("de", "Gummies", "Imported from Europe.", false)]
    [TestCase("it", "Little bites", "A little treat.", false)]
    [TestCase("ca", "Candy", "American candy.", false)]
    [TestCase("jp", "Matcha", "Premium Japanese-matcha cream.", true)]
    [TestCase("invalid", "Italian wafers", "Italian wafers", false)]
    [TestCase(null, "Gummies", null, true)]
    public void MatchesExplicitCountryReferencesOnly(string code, string name, string description, bool expected)
    {
        var product = new Product { Name = name, ShortDescription = description };
        Assert.That(ProductCountryFilter.Predicate(code).Compile()(product), Is.EqualTo(expected));
    }

    [Test]
    public void FiltersBeforePagingAndPreservesPriceOrdering()
    {
        var products = new[]
        {
            new Product { Id = 1, Name = "German gummies", Price = 1 },
            new Product { Id = 2, Name = "Italian wafers", Price = 3 },
            new Product { Id = 3, Name = "Italian cookies", Price = 2 }
        }.AsQueryable();
        var filtered = products.Where(ProductCountryFilter.Predicate("it")).OrderBy(p => p.Price);
        Assert.That(filtered.Count(), Is.EqualTo(2));
        Assert.That(filtered.Skip(1).Take(1).Single().Id, Is.EqualTo(2));
    }

    [Test]
    public void PredicateTranslatesToSqlAndPaginatesInDatabase()
    {
        using var db = new DataConnection(new DataOptions().UseConnectionString(SQLiteTools.GetDataProvider(SQLiteProvider.Microsoft), "Data Source=:memory:"));
        using var table = db.CreateTempTable<Product>();
        db.Insert(new Product { Id = 1, Name = "German gummies", ShortDescription = "Imported from Europe.", Price = 1 });
        db.Insert(new Product { Id = 2, Name = "Wafers", ShortDescription = "Crispy Italian wafers.", Price = 3 });
        db.Insert(new Product { Id = 3, Name = "Italian cookies", Price = 2 });
        var query = table.Where(ProductCountryFilter.Predicate("it")).OrderBy(p => p.Price);
        Assert.That(query.Count(), Is.EqualTo(2));
        Assert.That(query.Skip(1).Take(1).Select(p => p.Name).Single(), Is.EqualTo("Wafers"));
    }
}
