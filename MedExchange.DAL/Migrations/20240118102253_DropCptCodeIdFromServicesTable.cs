using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class DropCptCodeIdFromServicesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Services_CptCodes_CptCodeId",
                table: "Services");


            migrationBuilder.DropIndex(
                name: "IX_Services_EntityId_CptCodeId_Id",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "CptCodeId",
                table: "Services");

            migrationBuilder.CreateIndex(
                name: "IX_Services_EntityId",
                table: "Services",
                column: "EntityId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Services_EntityId",
                table: "Services");

            migrationBuilder.AddColumn<Guid>(
                name: "CptCodeId",
                table: "Services",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Services_EntityId_CptCodeId_Id",
                table: "Services",
                columns: new[] { "EntityId", "CptCodeId", "Id" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Services_CptCodes_CptCodeId",
                table: "Services",
                column: "CptCodeId",
                principalTable: "CptCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
