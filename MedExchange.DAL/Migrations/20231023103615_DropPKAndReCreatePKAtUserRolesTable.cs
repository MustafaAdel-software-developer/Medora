using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class DropPKAndReCreatePKAtUserRolesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
            name: "PK_UserRoles",
            schema: "identity",
            table: "UserRoles"
            );

            migrationBuilder.AddPrimaryKey(
            name: "PK_UserRoles",
            schema: "identity",
            table: "UserRoles",
            columns: new[] { "UserId", "RoleId", "EntityId" }
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddPrimaryKey(
                name: "PK_UserRoles",
                schema: "identity",
                table: "UserRoles",
                columns: new[] { "UserId", "RoleId" }
            );

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserRoles",
                schema: "identity",
                table: "UserRoles"
            );
        }
    }
}