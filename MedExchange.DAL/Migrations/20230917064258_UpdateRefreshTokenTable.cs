using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class UpdateRefreshTokenTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
            name: "PK_RefreshTokens",
            schema: "identity",
            table: "RefreshTokens");

            migrationBuilder.DropColumn(
                name: "Id",
                schema: "identity",
                table: "RefreshTokens");

            migrationBuilder.AddColumn<Guid>(
            name: "Id",
            schema: "identity",
            table: "RefreshTokens",
            type: "uniqueidentifier",
            nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
            name: "Id",
            schema: "identity",
            table: "RefreshTokens");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                schema: "identity",
                table: "RefreshTokens",
                type: "int",
                nullable: true,
                defaultValue: 0);

            migrationBuilder.DropPrimaryKey(
            name: "PK_RefreshTokens",
            schema: "identity",
            table: "RefreshTokens");
        }
    }
}