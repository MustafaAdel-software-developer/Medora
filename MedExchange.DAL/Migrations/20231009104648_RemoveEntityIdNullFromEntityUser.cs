using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class RemoveEntityIdNullFromEntityUser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EntityUsers_Entity_EntityId",
                table: "EntityUsers");

            migrationBuilder.DropIndex(
                name: "IX_EntityUsers_EntityId_ApplicationUserId",
                table: "EntityUsers");

            migrationBuilder.AlterColumn<Guid>(
                name: "EntityId",
                table: "EntityUsers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EntityUsers_EntityId_ApplicationUserId",
                table: "EntityUsers",
                columns: new[] { "EntityId", "ApplicationUserId" },
                unique: true,
                filter: "[ApplicationUserId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_EntityUsers_Entity_EntityId",
                table: "EntityUsers",
                column: "EntityId",
                principalTable: "Entity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EntityUsers_Entity_EntityId",
                table: "EntityUsers");

            migrationBuilder.DropIndex(
                name: "IX_EntityUsers_EntityId_ApplicationUserId",
                table: "EntityUsers");

            migrationBuilder.AlterColumn<Guid>(
                name: "EntityId",
                table: "EntityUsers",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.CreateIndex(
                name: "IX_EntityUsers_EntityId_ApplicationUserId",
                table: "EntityUsers",
                columns: new[] { "EntityId", "ApplicationUserId" },
                unique: true,
                filter: "[EntityId] IS NOT NULL AND [ApplicationUserId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_EntityUsers_Entity_EntityId",
                table: "EntityUsers",
                column: "EntityId",
                principalTable: "Entity",
                principalColumn: "Id");
        }
    }
}