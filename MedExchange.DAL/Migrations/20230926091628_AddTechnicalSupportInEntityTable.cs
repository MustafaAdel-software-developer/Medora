using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddTechnicalSupportInEntityTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TechnicalSupportEmail",
                table: "Entity",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TechnicalSupportName",
                table: "Entity",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TechnicalSupportPhoneNumber",
                table: "Entity",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TechnicalSupportEmail",
                table: "Entity");

            migrationBuilder.DropColumn(
                name: "TechnicalSupportName",
                table: "Entity");

            migrationBuilder.DropColumn(
                name: "TechnicalSupportPhoneNumber",
                table: "Entity");
        }
    }
}