using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddGeneralSettings : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DefaultTimeZone",
                table: "Entity",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsIncludeOrderBarcodeOnCheckInPass",
                table: "Entity",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.Sql(@"
                UPDATE Entity
                SET DefaultTimeZone = 'America/Chicago'
                WHERE DefaultTimeZone IS NULL;
            ");

            migrationBuilder.Sql(@"
                UPDATE Entity
                SET IsIncludeOrderBarcodeOnCheckInPass = 1
                WHERE IsIncludeOrderBarcodeOnCheckInPass = 0;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
             migrationBuilder.DropColumn(
                name: "DefaultTimeZone",
                table: "Entity");

            migrationBuilder.DropColumn(
                name: "IsIncludeOrderBarcodeOnCheckInPass",
                table: "Entity");
        }
    }
}
