using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddAccountEncounterIdentifierColumnToOrdersTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AccountEncounterIdentifier",
                table: "Orders",
                type: "varchar(1000)",
                maxLength: 1000,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountEncounterIdentifier",
                table: "Orders");
        }
    }
}
