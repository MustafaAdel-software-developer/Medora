using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Medora.DAL.Migrations
{
    public partial class AddLastLoginColumnToEntityUsers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastLoginTime",
                table: "EntityUsers",
                type: "datetime2",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastLoginTime",
                table: "EntityUsers");
        }
    }
}