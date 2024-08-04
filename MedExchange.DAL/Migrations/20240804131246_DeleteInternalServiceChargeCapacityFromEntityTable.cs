using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class DeleteInternalServiceChargeCapacityFromEntityTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InternalServiceChargeCapacity",
                table: "Entity");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "InternalServiceChargeCapacity",
                table: "Entity",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
