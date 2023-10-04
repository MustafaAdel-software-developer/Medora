using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class ChangeTheNamesOfSomeAttributesInTaxonomiesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DisplayName",
                table: "Taxonomies",
                newName: "Label");

            migrationBuilder.RenameColumn(
                name: "TaxonomyId",
                table: "Taxonomies",
                newName: "Key");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Label",
                table: "Taxonomies",
                newName: "DisplayName");

            migrationBuilder.RenameColumn(
                name: "Key",
                table: "Taxonomies",
                newName: "TaxonomyId");
        }
    }
}