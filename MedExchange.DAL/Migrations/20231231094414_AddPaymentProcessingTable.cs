using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddPaymentProcessingTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PaymentProcessing",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    status = table.Column<int>(type: "int", nullable: false),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentProcessing", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentProcessing_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StripeTransactions_PaymentProcessingId",
                table: "StripeTransactions",
                column: "PaymentProcessingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PaymentProcessing_OrderId",
                table: "PaymentProcessing",
                column: "OrderId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_StripeTransactions_PaymentProcessing_PaymentProcessingId",
                table: "StripeTransactions",
                column: "PaymentProcessingId",
                principalTable: "PaymentProcessing",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StripeTransactions_PaymentProcessing_PaymentProcessingId",
                table: "StripeTransactions");

            migrationBuilder.DropTable(
                name: "PaymentProcessing");

            migrationBuilder.DropIndex(
                name: "IX_StripeTransactions_PaymentProcessingId",
                table: "StripeTransactions");
        }
    }
}