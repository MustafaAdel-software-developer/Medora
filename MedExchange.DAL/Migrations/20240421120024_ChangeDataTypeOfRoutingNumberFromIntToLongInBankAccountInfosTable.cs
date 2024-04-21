using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class ChangeDataTypeOfRoutingNumberFromIntToLongInBankAccountInfosTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
            name: "IX_BankAccountInfos_RoutingNumber_IsDeleted",
            table: "BankAccountInfos");

            migrationBuilder.AlterColumn<long>(
                name: "RoutingNumber",
                table: "BankAccountInfos",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

           migrationBuilder.CreateIndex(
           name: "IX_BankAccountInfos_RoutingNumber_IsDeleted",
           table: "BankAccountInfos",
           columns: new[] { "BankAccountNumber", "IsDeleted" },
           unique: true,
           filter: "[IsDeleted] = 0");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BankAccountInfos_RoutingNumber_IsDeleted",
                table: "BankAccountInfos");

            migrationBuilder.AlterColumn<int>(
                name: "RoutingNumber",
                table: "BankAccountInfos",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.CreateIndex(
                name: "IX_BankAccountInfos_RoutingNumber_IsDeleted",
                table: "BankAccountInfos",
                columns: new[] { "BankAccountNumber", "IsDeleted" });
        }

    }
}
