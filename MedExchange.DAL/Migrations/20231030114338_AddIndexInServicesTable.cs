using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddIndexInServicesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Services_CptCodeId",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_Services_EntityId",
                table: "Services");

            migrationBuilder.CreateIndex(
                name: "IX_Services_EntityId_CptCodeId_Id",
                table: "Services",
                columns: new[] { "EntityId", "CptCodeId", "Id" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Services_EntityId_CptCodeId_Id",
                table: "Services");

            migrationBuilder.CreateIndex(
                name: "IX_Services_EntityId",
                table: "Services",
                column: "EntityId");

            migrationBuilder.CreateIndex(
                name: "IX_Services_CptCodeId",
                table: "Services",
                column: "CptCodeId");
        }
    }
}