using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class UpdateEntityTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EntityPrincipalAddress",
                table: "Entity");

            migrationBuilder.DropColumn(
                name: "RegisteredAgentAddress",
                table: "Entity");

            migrationBuilder.AddColumn<Guid>(
                name: "EntityPrincipalAddressId",
                table: "Entity",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<bool>(
                name: "IsEnabled",
                table: "Entity",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsRenderingEnabled",
                table: "Entity",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RegisteredAgentAddressId",
                table: "Entity",
                type: "uniqueidentifier",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EntityPrincipalAddressId",
                table: "Entity");

            migrationBuilder.DropColumn(
                name: "IsEnabled",
                table: "Entity");

            migrationBuilder.DropColumn(
                name: "IsRenderingEnabled",
                table: "Entity");

            migrationBuilder.DropColumn(
                name: "RegisteredAgentAddressId",
                table: "Entity");

            migrationBuilder.AddColumn<string>(
                name: "EntityPrincipalAddress",
                table: "Entity",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RegisteredAgentAddress",
                table: "Entity",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}