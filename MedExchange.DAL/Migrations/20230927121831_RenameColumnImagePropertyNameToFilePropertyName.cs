using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class RenameColumnImagePropertyNameToFilePropertyName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImagePropertyName",
                table: "FileDetails",
                newName: "FilePropertyName");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FilePropertyName",
                table: "FileDetails",
                newName: "ImagePropertyName");
        }
    }
}