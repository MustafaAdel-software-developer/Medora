using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Medora.DAL.Migrations
{
    public partial class AddSendCheckInPassColumnToServicesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "SendCheckInPass",
                table: "Services",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SendCheckInPass",
                table: "Services");
        }
    }
}
