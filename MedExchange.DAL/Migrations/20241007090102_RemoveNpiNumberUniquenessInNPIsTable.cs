using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class RemoveNpiNumberUniquenessInNPIsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NPIs_NpiNumber",
                table: "NPIs");

            migrationBuilder.CreateIndex(
                name: "IX_NPIs_NpiNumber",
                table: "NPIs",
                column: "NpiNumber");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NPIs_NpiNumber",
                table: "NPIs");


            migrationBuilder.CreateIndex(
                name: "IX_NPIs_NpiNumber",
                table: "NPIs",
                column: "NpiNumber",
                unique: true,
                filter: "[NpiNumber] IS NOT NULL");
        }
    }
}
