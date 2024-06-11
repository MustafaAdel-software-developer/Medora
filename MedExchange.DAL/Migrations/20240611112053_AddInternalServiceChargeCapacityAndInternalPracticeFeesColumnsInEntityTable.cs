using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddInternalServiceChargeCapacityAndInternalPracticeFeesColumnsInEntityTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "InternalPracticeFees",
                table: "Entity",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 5m);

            migrationBuilder.AddColumn<decimal>(
                name: "InternalServiceChargeCapacity",
                table: "Entity",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 200m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InternalPracticeFees",
                table: "Entity");

            migrationBuilder.DropColumn(
                name: "InternalServiceChargeCapacity",
                table: "Entity");
        }
    }
}
