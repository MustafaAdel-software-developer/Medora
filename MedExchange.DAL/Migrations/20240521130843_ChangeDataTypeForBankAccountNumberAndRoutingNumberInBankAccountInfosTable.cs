using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class ChangeDataTypeForBankAccountNumberAndRoutingNumberInBankAccountInfosTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
            name: "IX_BankAccountInfos_BankAccountNumber_IsDeleted",
            table: "BankAccountInfos");

            migrationBuilder.DropIndex(
            name: "IX_BankAccountInfos_RoutingNumber_IsDeleted",
            table: "BankAccountInfos");
           
            migrationBuilder.AlterColumn<string>(
                name: "RoutingNumber",
                table: "BankAccountInfos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<string>(
                name: "BankAccountNumber",
                table: "BankAccountInfos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
            name: "IX_BankAccountInfos_BankAccountNumber_IsDeleted",
            table: "BankAccountInfos",
            columns: new[] { "BankAccountNumber", "IsDeleted" },
            unique: true);
           
            migrationBuilder.CreateIndex(
            name: "IX_BankAccountInfos_RoutingNumber_IsDeleted",
            table: "BankAccountInfos",
            columns: new[] { "BankAccountNumber", "IsDeleted" },
            unique: true);

            migrationBuilder.AlterColumn<long>(
                name: "RoutingNumber",
                table: "BankAccountInfos",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "BankAccountNumber",
                table: "BankAccountInfos",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
