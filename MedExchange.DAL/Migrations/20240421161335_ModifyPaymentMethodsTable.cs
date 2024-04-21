using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class ModifyPaymentMethodsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PaymentMethods_EntityUsers_EntityUsersId",
                table: "PaymentMethods");

            migrationBuilder.DropIndex(
                name: "IX_PaymentMethods_EntityUsersId",
                table: "PaymentMethods");

            migrationBuilder.DropColumn(
                name: "EntityUsersId",
                table: "PaymentMethods");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EntityUsersId",
                table: "PaymentMethods",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_PaymentMethods_EntityUsersId",
                table: "PaymentMethods",
                column: "EntityUsersId");

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentMethods_EntityUsers_EntityUsersId",
                table: "PaymentMethods",
                column: "EntityUsersId",
                principalTable: "EntityUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
