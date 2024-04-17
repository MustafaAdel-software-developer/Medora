using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddServiceChargeCapacityColumnInEntityTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ServiceChargeCapacity",
                table: "Entity",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 500m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ServiceChargeCapacity",
                table: "Entity");
        }
    }
}
