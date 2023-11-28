using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddUniqueIndexForBankAccountNumberAndRoutingNumberAtBankAccountInfosTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_BankAccountInfos_BankAccountNumber",
                table: "BankAccountInfos",
                column: "BankAccountNumber",
                unique: true,
                filter: "[BankAccountNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
               name: "IX_BankAccountInfos_RoutingNumber",
               table: "BankAccountInfos",
               column: "RoutingNumber",
               unique: true,
               filter: "[RoutingNumber] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BankAccountInfos_BankAccountNumber",
                table: "BankAccountInfos");
            migrationBuilder.DropIndex(
                name: "IX_BankAccountInfos_RoutingNumber",
                table: "BankAccountInfos");
        }
    }
}