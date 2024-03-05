using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class SetPatientNameColumnIsRequiredInOrderTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
              name: "PatientName",
              table: "Orders",
              type: "nvarchar(max)",
              nullable: false,
              oldClrType: typeof(string),
              oldType: "nvarchar(max)",
              oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
              name: "PatientName",
              table: "Orders",
              type: "nvarchar(max)",
              nullable: true,
              oldClrType: typeof(string),
              oldType: "nvarchar(max)");
        }
    }
}
