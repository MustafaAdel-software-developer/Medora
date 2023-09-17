using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddPKToRefreshTokensTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
            name: "Id",
            schema: "identity",
            table: "RefreshTokens",
            nullable: false,
            oldNullable: true);

            migrationBuilder.AddPrimaryKey(
            name: "PK_RefreshTokens",
            schema: "identity",
            table: "RefreshTokens",
            column: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
             name: "Id",
             schema: "identity",
             table: "RefreshTokens",
             nullable: false,
             oldNullable: true);

            migrationBuilder.DropPrimaryKey(
           name: "PK_RefreshTokens",
           schema: "identity",
           table: "RefreshTokens");
        }
    }
}