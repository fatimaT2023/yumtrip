using FluentMigrator;
using FluentMigrator.Builders.Create.Table;
using Nop.Core.Domain.Customers;
using Nop.Data.Extensions;
using Nop.Data.Mapping;
using Nop.Data.Mapping.Builders;
using Nop.Data.Migrations;
using Nop.Plugin.Misc.StoreReviews.Domain;

namespace Nop.Plugin.Misc.StoreReviews.Data;

public class ReviewNames : INameCompatibility
{
    public Dictionary<Type, string> TableNames => new() { [typeof(StoreReview)] = "YumtripReview", [typeof(ReviewLike)] = "YumtripReviewLike" };
    public Dictionary<(Type, string), string> ColumnName => [];
}

public class StoreReviewBuilder : NopEntityBuilder<StoreReview>
{
    public override void MapEntity(CreateTableExpressionBuilder table) => table
        .WithColumn(nameof(StoreReview.CustomerId)).AsInt32().ForeignKey<Customer>()
        .WithColumn(nameof(StoreReview.FirstName)).AsString(StoreReviewsDefaults.NameLength).Nullable()
        .WithColumn(nameof(StoreReview.Body)).AsString(StoreReviewsDefaults.MaxLength).NotNullable();
}

//CustomerId has no foreign key: SQL Server refuses two cascade paths from Customer. CustomerDeletedConsumer removes the likes with the account.
public class ReviewLikeBuilder : NopEntityBuilder<ReviewLike>
{
    public override void MapEntity(CreateTableExpressionBuilder table) => table
        .WithColumn(nameof(ReviewLike.ReviewId)).AsInt32().ForeignKey<StoreReview>();
}

[NopMigration("2026-12-20 01:00:00", "Misc.StoreReviews schema", MigrationProcessType.Installation)]
public class SchemaMigration : Migration
{
    public override void Up()
    {
        this.CreateTableIfNotExists<StoreReview>();
        this.CreateTableIfNotExists<ReviewLike>();

        //the database itself keeps the rules "one review per customer" and "one like per review", also when two requests arrive together
        if (!Schema.Table("YumtripReview").Index("UX_YumtripReview_CustomerId").Exists())
            Create.Index("UX_YumtripReview_CustomerId").OnTable("YumtripReview").OnColumn(nameof(StoreReview.CustomerId)).Ascending().WithOptions().Unique();
        if (!Schema.Table("YumtripReviewLike").Index("UX_YumtripReviewLike_ReviewId_CustomerId").Exists())
            Create.Index("UX_YumtripReviewLike_ReviewId_CustomerId").OnTable("YumtripReviewLike")
                .OnColumn(nameof(ReviewLike.ReviewId)).Ascending().OnColumn(nameof(ReviewLike.CustomerId)).Ascending().WithOptions().Unique();
    }

    public override void Down()
    {
        this.DeleteTableIfExists<ReviewLike>();
        this.DeleteTableIfExists<StoreReview>();
    }
}
