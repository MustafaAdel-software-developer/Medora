using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddIsEnabledInAllTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsEnabled",
                table: "States",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEnabled",
                schema: "identity",
                table: "RefreshTokens",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEnabled",
                table: "NPIs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEnabled",
                table: "MedicalLicenses",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEnabled",
                table: "JoiningRequests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEnabled",
                table: "Invitations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEnabled",
                table: "Identifications",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEnabled",
                table: "FileDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEnabled",
                table: "DueDiligenceVerificationQueues",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEnabled",
                table: "AssignTaxonomies",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEnabled",
                table: "Addresses",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsEnabled",
                table: "Taxonomies");

            migrationBuilder.DropColumn(
                name: "IsEnabled",
                table: "States");

            migrationBuilder.DropColumn(
                name: "IsEnabled",
                schema: "identity",
                table: "RefreshTokens");

            migrationBuilder.DropColumn(
                name: "IsEnabled",
                table: "NPIs");

            migrationBuilder.DropColumn(
                name: "IsEnabled",
                table: "MedicalLicenses");

            migrationBuilder.DropColumn(
                name: "IsEnabled",
                table: "JoiningRequests");

            migrationBuilder.DropColumn(
                name: "IsEnabled",
                table: "Invitations");

            migrationBuilder.DropColumn(
                name: "IsEnabled",
                table: "Identifications");

            migrationBuilder.DropColumn(
                name: "IsEnabled",
                table: "FileDetails");

            migrationBuilder.DropColumn(
                name: "IsEnabled",
                table: "DueDiligenceVerificationQueues");

            migrationBuilder.DropColumn(
                name: "IsEnabled",
                table: "AssignTaxonomies");

            migrationBuilder.DropColumn(
                name: "IsEnabled",
                table: "Addresses");
        }
    }
}