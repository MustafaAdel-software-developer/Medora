using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class ModifiedBankAccountInfosIndex : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
            name: "IX_BankAccountInfos_BankAccountNumber",
            table: "BankAccountInfos");

            migrationBuilder.CreateIndex(
            name: "IX_BankAccountInfos_BankAccountNumber_IsDeleted",
            table: "BankAccountInfos",
            columns: new[] { "BankAccountNumber", "IsDeleted" },
            unique: true);

            migrationBuilder.DropIndex(
            name: "IX_BankAccountInfos_RoutingNumber",
            table: "BankAccountInfos");

            migrationBuilder.CreateIndex(
            name: "IX_BankAccountInfos_RoutingNumber_IsDeleted",
            table: "BankAccountInfos",
            columns: new[] { "RoutingNumber", "IsDeleted" },
            unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BankAccountInfos_BankAccountNumber_IsDeleted",
                table: "BankAccountInfos");

            migrationBuilder.CreateIndex(
                name: "IX_BankAccountInfos_BankAccountNumber",
                table: "BankAccountInfos",
                column: "BankAccountNumber",
                unique: true);

            migrationBuilder.DropIndex(
                name: "IX_BankAccountInfos_RoutingNumber_IsDeleted",
                table: "BankAccountInfos");

            migrationBuilder.CreateIndex(
                name: "IX_BankAccountInfos_RoutingNumber",
                table: "BankAccountInfos",
                column: "RoutingNumber",
                unique: true);
        }

    }
}
