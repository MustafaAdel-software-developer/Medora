using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class RemoveCptCodeIdIndexFromBillableItemsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BillableItems_CptCodeId",
                table: "BillableItems");

            migrationBuilder.CreateIndex(
                name: "IX_BillableItems_CptCodeId",
                table: "BillableItems",
                column: "CptCodeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BillableItems_CptCodeId",
                table: "BillableItems");

            migrationBuilder.CreateIndex(
                name: "IX_BillableItems_CptCodeId",
                table: "BillableItems",
                column: "CptCodeId",
                unique: true);
        }
    }
}
