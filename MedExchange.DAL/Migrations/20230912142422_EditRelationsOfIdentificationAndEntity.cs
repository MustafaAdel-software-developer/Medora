using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class EditRelationsOfIdentificationAndEntity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Identification_EntityId",
                table: "Identification");

            migrationBuilder.CreateIndex(
                name: "IX_Identification_EntityId",
                table: "Identification",
                column: "EntityId",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Identification_EntityId",
                table: "Identification");

            migrationBuilder.CreateIndex(
                name: "IX_Identification_EntityId",
                table: "Identification",
                column: "EntityId");
        }
    }
}