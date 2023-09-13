using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class MakeEntityIdAndUserIdInIdentificationNullable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Identifications_Entity_EntityId",
                table: "Identifications");

            migrationBuilder.DropIndex(
                name: "IX_Identifications_EntityId",
                table: "Identifications");

            migrationBuilder.AlterColumn<Guid>(
                name: "EntityId",
                table: "Identifications",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddForeignKey(
                name: "FK_Identifications_Entity_EntityId",
                table: "Identifications",
                column: "EntityId",
                principalTable: "Entity",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Identifications_Entity_EntityId",
                table: "Identifications");

            migrationBuilder.DropIndex(
                name: "IX_Identifications_EntityId",
                table: "Identifications");

            migrationBuilder.AlterColumn<Guid>(
                name: "EntityId",
                table: "Identifications",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Identifications_EntityId",
                table: "Identifications",
                column: "EntityId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Identifications_Entity_EntityId",
                table: "Identifications",
                column: "EntityId",
                principalTable: "Entity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}