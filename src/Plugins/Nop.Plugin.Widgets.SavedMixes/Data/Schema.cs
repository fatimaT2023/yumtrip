using FluentMigrator;
using FluentMigrator.Builders.Create.Table;
using Nop.Core.Domain.Customers;
using Nop.Data.Extensions;
using Nop.Data.Mapping;
using Nop.Data.Mapping.Builders;
using Nop.Data.Migrations;
using Nop.Plugin.Widgets.SavedMixes.Domain;

namespace Nop.Plugin.Widgets.SavedMixes.Data;

public class MixNames : INameCompatibility
{
    public Dictionary<Type, string> TableNames => new() { [typeof(Mix)] = "YumtripMix", [typeof(MixItem)] = "YumtripMixItem" };
    public Dictionary<(Type, string), string> ColumnName => [];
}

public class MixBuilder : NopEntityBuilder<Mix>
{
    public override void MapEntity(CreateTableExpressionBuilder table) => table
        .WithColumn(nameof(Mix.Name)).AsString(SavedMixesDefaults.NameLength).NotNullable()
        .WithColumn(nameof(Mix.CustomerId)).AsInt32().ForeignKey<Customer>();
}

public class MixItemBuilder : NopEntityBuilder<MixItem>
{
    public override void MapEntity(CreateTableExpressionBuilder table) => table
        .WithColumn(nameof(MixItem.MixId)).AsInt32().ForeignKey<Mix>();
}

[NopMigration("2026-12-19 16:00:00", "Widgets.SavedMixes schema", MigrationProcessType.Installation)]
public class SchemaMigration : Migration
{
    public override void Up()
    {
        this.CreateTableIfNotExists<Mix>();
        this.CreateTableIfNotExists<MixItem>();
    }

    public override void Down()
    {
        this.DeleteTableIfExists<MixItem>();
        this.DeleteTableIfExists<Mix>();
    }
}
