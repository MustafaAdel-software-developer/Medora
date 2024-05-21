using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class RemoveModelIdAndModelTypeFromStripeTransactions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ModelId",
                table: "StripeTransactions");

            migrationBuilder.DropColumn(
                name: "ModelType",
                table: "StripeTransactions");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ModelId",
                table: "StripeTransactions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "ModelType",
                table: "StripeTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
