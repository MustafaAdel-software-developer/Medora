using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class CreateEntityUserPreferencesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EntityUserPreferences",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EntityUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntityUserPreferences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EntityUserPreferences_EntityUsers_EntityUserId",
                        column: x => x.EntityUserId,
                        principalTable: "EntityUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EntityUserPreferences_EntityUserId_Key",
                table: "EntityUserPreferences",
                columns: new[] { "EntityUserId", "Key" },
                unique: true);

            migrationBuilder.Sql(@"
                INSERT INTO EntityUserPreferences (Id, [Key], [Value], EntityUserId, CreatedAt, IsDeleted, IsEnabled)
                SELECT NEWID(), 'LastDashboardView', CAST(LastDashboardView AS NVARCHAR(100)), Id, GETDATE(), 0, 1
                FROM EntityUsers
                WHERE LastDashboardView IS NOT NULL;

                INSERT INTO EntityUserPreferences (Id, [Key], [Value], EntityUserId, CreatedAt, IsDeleted, IsEnabled)
                SELECT NEWID(), 'IsDefaultPractice', CAST(IsDefaultPractice AS NVARCHAR(10)), Id, GETDATE(), 0, 1
                FROM EntityUsers;

                INSERT INTO EntityUserPreferences (Id, [Key], [Value], EntityUserId, CreatedAt, IsDeleted, IsEnabled)
                SELECT NEWID(), 'IsBannerRead', CAST(IsBannerRead AS NVARCHAR(10)), Id, GETDATE(), 0, 1
                FROM EntityUsers;
            ");

            migrationBuilder.DropColumn(
                name: "IsBannerRead",
                table: "EntityUsers");

            migrationBuilder.DropColumn(
                name: "IsDefaultPractice",
                table: "EntityUsers");

            migrationBuilder.DropColumn(
                name: "LastDashboardView",
                table: "EntityUsers");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AddColumn<bool>(
                name: "IsBannerRead",
                table: "EntityUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDefaultPractice",
                table: "EntityUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "LastDashboardView",
                table: "EntityUsers",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.Sql(@"
                UPDATE eu
                SET eu.LastDashboardView = CAST(eup.Value AS INT)
                FROM EntityUsers eu
                INNER JOIN EntityUserPreferences eup ON eu.Id = eup.EntityUserId
                WHERE eup.[Key] = 'LastDashboardView';

                UPDATE eu
                SET eu.IsDefaultPractice = CASE WHEN eup.Value = 'true' THEN 1 ELSE 0 END
                FROM EntityUsers eu
                INNER JOIN EntityUserPreferences eup ON eu.Id = eup.EntityUserId
                WHERE eup.[Key] = 'IsDefaultPractice';

                UPDATE eu
                SET eu.IsBannerRead = CASE WHEN eup.Value = 'true' THEN 1 ELSE 0 END
                FROM EntityUsers eu
                INNER JOIN EntityUserPreferences eup ON eu.Id = eup.EntityUserId
                WHERE eup.[Key] = 'IsBannerRead';
            ");

            migrationBuilder.DropTable(
                name: "EntityUserPreferences");

        }
    }
}
