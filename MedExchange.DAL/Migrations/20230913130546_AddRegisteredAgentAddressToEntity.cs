using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddRegisteredAgentAddressToEntity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "EntityUsers");

            migrationBuilder.AddColumn<string>(
                name: "RegisteredAgentAddress",
                table: "Entity",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RegisteredAgentAddress",
                table: "Entity");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "EntityUsers",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}