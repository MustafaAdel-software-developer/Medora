using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class MadeNPINumberUnique : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE [NPIs] SET [NpiNumber] = N'6843795144' WHERE [Id] = N'73e2e10d-0a20-4f1c-121a-08dbd9652a4e'");

            migrationBuilder.AlterColumn<string>(
                name: "NpiNumber",
                table: "NPIs",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NPIs_NpiNumber",
                table: "NPIs",
                column: "NpiNumber",
                unique: true,
                filter: "[NpiNumber] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NPIs_NpiNumber",
                table: "NPIs");

            migrationBuilder.AlterColumn<string>(
                name: "NpiNumber",
                table: "NPIs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);
        }
    }
}