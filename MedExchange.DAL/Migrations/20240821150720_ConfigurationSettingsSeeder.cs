using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class ConfigurationSettingsSeeder : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ConfigurationSettings",
                columns: new[] { "Id", "Key", "Value", "CreatedAt", "DeletedAt", "IsDeleted", "IsEnabled", },
                values: new object[] { Guid.NewGuid(), "IsTwilioEnabled", "false", System.DateTime.UtcNow, null, false, true });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ConfigurationSettings",
                keyColumn: "Key",
                keyValue: "IsTwilioEnabled");
        }
    }
}