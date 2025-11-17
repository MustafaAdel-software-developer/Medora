using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddBackAccountIdToPaymentProcessingTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "BankAccountId",
                table: "PaymentProcessing",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PaymentProcessing_BankAccountId",
                table: "PaymentProcessing",
                column: "BankAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentProcessing_BankAccountInfos_BankAccountId",
                table: "PaymentProcessing",
                column: "BankAccountId",
                principalTable: "BankAccountInfos",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PaymentProcessing_BankAccountInfos_BankAccountId",
                table: "PaymentProcessing");

            migrationBuilder.DropIndex(
                name: "IX_PaymentProcessing_BankAccountId",
                table: "PaymentProcessing");

            migrationBuilder.DropColumn(
                name: "BankAccountId",
                table: "PaymentProcessing");
        }
    }
}
