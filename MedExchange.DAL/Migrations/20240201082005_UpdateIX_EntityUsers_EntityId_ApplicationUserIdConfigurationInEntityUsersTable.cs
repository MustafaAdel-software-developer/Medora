using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class UpdateIX_EntityUsers_EntityId_ApplicationUserIdConfigurationInEntityUsersTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EntityUsers_EntityId_ApplicationUserId",
                table: "EntityUsers");

            migrationBuilder.DropIndex(
                name: "IX_BillableItems_CptCodeId",
                table: "BillableItems");

            migrationBuilder.CreateIndex(
                name: "IX_EntityUsers_EntityId_ApplicationUserId",
                table: "EntityUsers",
                columns: new[] { "EntityId", "ApplicationUserId" });

            migrationBuilder.CreateIndex(
                name: "IX_BillableItems_CptCodeId",
                table: "BillableItems",
                column: "CptCodeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EntityUsers_EntityId_ApplicationUserId",
                table: "EntityUsers");

            migrationBuilder.DropIndex(
                name: "IX_BillableItems_CptCodeId",
                table: "BillableItems");

            migrationBuilder.CreateIndex(
                name: "IX_EntityUsers_EntityId_ApplicationUserId",
                table: "EntityUsers",
                columns: new[] { "EntityId", "ApplicationUserId" },
                unique: true,
                filter: "[ApplicationUserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BillableItems_CptCodeId",
                table: "BillableItems",
                column: "CptCodeId",
                unique: true);
        }
    }
}
