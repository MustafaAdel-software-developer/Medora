using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class RemoveTaxIdUniqueIndexFromIdentificationTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Identifications_TaxID",
                table: "Identifications");

            migrationBuilder.CreateIndex(
                name: "IX_Identifications_TaxID",
                table: "Identifications",
                column: "TaxID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Identifications_TaxID",
                table: "Identifications");

            migrationBuilder.CreateIndex(
                name: "IX_Identifications_TaxID",
                table: "Identifications",
                column: "TaxID",
                unique: true,
                filter: "[TaxID] IS NOT NULL");
        }
    }
}
