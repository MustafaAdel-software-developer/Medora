using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddedBaseDtoFieldsToTaxonomiesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Taxonomies",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Taxonomies",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Taxonomies",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Taxonomies",
                type: "datetime2",
                nullable: true);
            migrationBuilder.AddColumn<bool>(
                name: "IsEnabled",
                table: "Taxonomies",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Taxonomies");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Taxonomies");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Taxonomies");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Taxonomies");
        }
    }
}