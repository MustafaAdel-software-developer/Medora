using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddResendConfirmationCodeDateColumnToPhoneNumbersConfirmationTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PhoneNumberVerificationCode",
                table: "PhoneNumbersConfirmation",
                newName: "PhoneNumberConfirmationCode");

            migrationBuilder.AddColumn<DateTime>(
                name: "ResendConfirmationCodeDate",
                table: "PhoneNumbersConfirmation",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResendConfirmationCodeDate",
                table: "PhoneNumbersConfirmation");

            migrationBuilder.RenameColumn(
                name: "PhoneNumberConfirmationCode",
                table: "PhoneNumbersConfirmation",
                newName: "PhoneNumberVerificationCode");
        }
    }
}
