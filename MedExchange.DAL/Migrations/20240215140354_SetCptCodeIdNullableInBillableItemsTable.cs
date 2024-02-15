using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class SetCptCodeIdNullableInBillableItemsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BillableItems_CptCodes_CptCodeId",
                table: "BillableItems");

            migrationBuilder.AlterColumn<Guid>(
                name: "CptCodeId",
                table: "BillableItems",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddForeignKey(
                name: "FK_BillableItems_CptCodes_CptCodeId",
                table: "BillableItems",
                column: "CptCodeId",
                principalTable: "CptCodes",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BillableItems_CptCodes_CptCodeId",
                table: "BillableItems");

            migrationBuilder.AlterColumn<Guid>(
                name: "CptCodeId",
                table: "BillableItems",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_BillableItems_CptCodes_CptCodeId",
                table: "BillableItems",
                column: "CptCodeId",
                principalTable: "CptCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
