using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class ChangeNameOfLastLogOutColumnToExpiresAllTokensIssuedBeforeInUsersTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LastLogOut",
                schema: "identity",
                table: "Users",
                newName: "ExpiresAllTokensIssuedBefore");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ExpiresAllTokensIssuedBefore",
                schema: "identity",
                table: "Users",
                newName: "LastLogOut");
        }
    }
}
