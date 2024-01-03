using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddMaxOrdersQuantityAndIsMaxOrdersExceededAtEntityTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsMaxOrdersExceeded",
                table: "Entity",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "MaxOrdersQuantity",
                table: "Entity",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsMaxOrdersExceeded",
                table: "Entity");

            migrationBuilder.DropColumn(
                name: "MaxOrdersQuantity",
                table: "Entity");
        }
    }
}
