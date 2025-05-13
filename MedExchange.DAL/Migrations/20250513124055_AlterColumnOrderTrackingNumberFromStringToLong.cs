using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AlterColumnOrderTrackingNumberFromStringToLong : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Orders_OrderTrackingNumber",
                table: "Orders");

            migrationBuilder.AlterColumn<long>(
                name: "OrderTrackingNumber",
                table: "Orders",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderTrackingNumber",
                table: "Orders",
                column: "OrderTrackingNumber",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Orders_OrderTrackingNumber",
                table: "Orders");

            migrationBuilder.AlterColumn<string>(
                name: "OrderTrackingNumber",
                table: "Orders",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderTrackingNumber",
                table: "Orders",
                column: "OrderTrackingNumber",
                unique: true,
                filter: "[OrderTrackingNumber] IS NOT NULL");
        }
    }
}
