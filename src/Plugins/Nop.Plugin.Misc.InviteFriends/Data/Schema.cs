using FluentMigrator;
using FluentMigrator.Builders.Create.Table;
using Nop.Core.Domain.Customers;
using Nop.Data.Extensions;
using Nop.Data.Mapping;
using Nop.Data.Mapping.Builders;
using Nop.Data.Migrations;
using Nop.Plugin.Misc.InviteFriends.Domain;

namespace Nop.Plugin.Misc.InviteFriends.Data;

public class InviteNames : INameCompatibility
{
    public Dictionary<Type, string> TableNames => new() { [typeof(InviteCode)] = "YumtripInviteCode", [typeof(Referral)] = "YumtripReferral" };
    public Dictionary<(Type, string), string> ColumnName => [];
}

public class InviteCodeBuilder : NopEntityBuilder<InviteCode>
{
    public override void MapEntity(CreateTableExpressionBuilder table) => table
        .WithColumn(nameof(InviteCode.CustomerId)).AsInt32().ForeignKey<Customer>()
        .WithColumn(nameof(InviteCode.Code)).AsString(20).NotNullable().Unique();
}

//FriendId has no foreign key: SQL Server refuses two cascade paths from Customer. EventConsumer removes the row with the friend's account.
public class ReferralBuilder : NopEntityBuilder<Referral>
{
    public override void MapEntity(CreateTableExpressionBuilder table) => table
        .WithColumn(nameof(Referral.InviterId)).AsInt32().ForeignKey<Customer>()
        .WithColumn(nameof(Referral.FriendId)).AsInt32().Unique();
}

[NopMigration("2026-12-19 18:00:00", "Misc.InviteFriends schema", MigrationProcessType.Installation)]
public class SchemaMigration : Migration
{
    public override void Up()
    {
        this.CreateTableIfNotExists<InviteCode>();
        this.CreateTableIfNotExists<Referral>();

        //one link for each customer. The foreign key already makes an index named IX_..., so this one has another name.
        if (!Schema.Table("YumtripInviteCode").Index("UX_YumtripInviteCode_CustomerId").Exists())
            Create.Index("UX_YumtripInviteCode_CustomerId").OnTable("YumtripInviteCode").OnColumn(nameof(InviteCode.CustomerId)).Ascending().WithOptions().Unique();
    }

    public override void Down()
    {
        this.DeleteTableIfExists<Referral>();
        this.DeleteTableIfExists<InviteCode>();
    }
}
