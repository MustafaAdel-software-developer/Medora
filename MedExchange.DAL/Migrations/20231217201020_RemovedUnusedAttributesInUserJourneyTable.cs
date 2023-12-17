using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class RemovedUnusedAttributesInUserJourneyTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "UserJourney");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "UserJourney");

            migrationBuilder.DropColumn(
                name: "IsEnabled",
                table: "UserJourney");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "UserJourney");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "UserJourney",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "UserJourney",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEnabled",
                table: "UserJourney",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "UserJourney",
                type: "datetime2",
                nullable: true);
        }
    }
}
