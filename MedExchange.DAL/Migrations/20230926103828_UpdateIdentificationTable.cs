using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class UpdateIdentificationTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SSN",
                table: "Identifications");

            migrationBuilder.AddColumn<Guid>(
                name: "IdentityImage",
                table: "Identifications",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SelfieImage",
                table: "Identifications",
                type: "uniqueidentifier",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IdentityImage",
                table: "Identifications");

            migrationBuilder.DropColumn(
                name: "SelfieImage",
                table: "Identifications");

            migrationBuilder.AddColumn<string>(
                name: "SSN",
                table: "Identifications",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}