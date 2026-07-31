using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Medora.DAL.Migrations
{
    public partial class RemoveRequiredDocsIdColumnFromServices : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequiredDocsId",
                table: "Services");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "RequiredDocsId",
                table: "Services",
                type: "uniqueidentifier",
                nullable: true);
        }
    }
}
