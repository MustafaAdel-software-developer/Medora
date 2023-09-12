using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddedAssignTaxonomiesRelations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "IdentifierId",
                table: "AssignTaxonomies",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<bool>(
                name: "IsPrimary",
                table: "AssignTaxonomies",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "TaxonomyId",
                table: "AssignTaxonomies",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_AssignTaxonomies_IdentifierId",
                table: "AssignTaxonomies",
                column: "IdentifierId");

            migrationBuilder.CreateIndex(
                name: "IX_AssignTaxonomies_TaxonomyId",
                table: "AssignTaxonomies",
                column: "TaxonomyId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssignTaxonomies_Identification_IdentifierId",
                table: "AssignTaxonomies",
                column: "IdentifierId",
                principalTable: "Identification",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AssignTaxonomies_Taxonomies_TaxonomyId",
                table: "AssignTaxonomies",
                column: "TaxonomyId",
                principalTable: "Taxonomies",
                principalColumn: "TaxonomyId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssignTaxonomies_Identification_IdentifierId",
                table: "AssignTaxonomies");

            migrationBuilder.DropForeignKey(
                name: "FK_AssignTaxonomies_Taxonomies_TaxonomyId",
                table: "AssignTaxonomies");

            migrationBuilder.DropIndex(
                name: "IX_AssignTaxonomies_IdentifierId",
                table: "AssignTaxonomies");

            migrationBuilder.DropIndex(
                name: "IX_AssignTaxonomies_TaxonomyId",
                table: "AssignTaxonomies");

            migrationBuilder.DropColumn(
                name: "IdentifierId",
                table: "AssignTaxonomies");

            migrationBuilder.DropColumn(
                name: "IsPrimary",
                table: "AssignTaxonomies");

            migrationBuilder.DropColumn(
                name: "TaxonomyId",
                table: "AssignTaxonomies");
        }
    }
}