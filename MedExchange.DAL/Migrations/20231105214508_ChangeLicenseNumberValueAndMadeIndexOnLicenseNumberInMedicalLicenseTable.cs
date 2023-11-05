using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class ChangeLicenseNumberValueAndMadeIndexOnLicenseNumberInMedicalLicenseTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE [MedicalLicenses] SET [LicenseNumber] = N'AB1234567891' WHERE [Id] = N'ea724106-c6f2-47d7-91d3-08dbd9652a57'");

            migrationBuilder.AlterColumn<string>(
                name: "LicenseNumber",
                table: "MedicalLicenses",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MedicalLicenses_LicenseNumber",
                table: "MedicalLicenses",
                column: "LicenseNumber",
                unique: true,
                filter: "[LicenseNumber] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MedicalLicenses_LicenseNumber",
                table: "MedicalLicenses");

            migrationBuilder.AlterColumn<string>(
                name: "LicenseNumber",
                table: "MedicalLicenses",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);
        }
    }
}