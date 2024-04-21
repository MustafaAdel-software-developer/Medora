using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddPaymentCustomersTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PaymentCustomerId",
                table: "PaymentMethods",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "PaymentCustomers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomerId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EntityUsersId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentCustomers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentCustomers_EntityUsers_EntityUsersId",
                        column: x => x.EntityUsersId,
                        principalTable: "EntityUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PaymentMethods_PaymentCustomerId",
                table: "PaymentMethods",
                column: "PaymentCustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentCustomers_EntityUsersId",
                table: "PaymentCustomers",
                column: "EntityUsersId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentMethods_PaymentCustomers_PaymentCustomerId",
                table: "PaymentMethods",
                column: "PaymentCustomerId",
                principalTable: "PaymentCustomers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PaymentMethods_PaymentCustomers_PaymentCustomerId",
                table: "PaymentMethods");

            migrationBuilder.DropTable(
                name: "PaymentCustomers");

            migrationBuilder.DropIndex(
                name: "IX_PaymentMethods_PaymentCustomerId",
                table: "PaymentMethods");

            migrationBuilder.DropColumn(
                name: "PaymentCustomerId",
                table: "PaymentMethods");
        }
    }
}