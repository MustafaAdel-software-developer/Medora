using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class UpdateHasSMSValueForRenderingProviderAtNotificationTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                 table: "Notifications",
                 keyColumn: "Id",
                 keyValue: "79ef6224-0c7a-4eff-9d59-4c66cd4d7ba1",
                 column: "HasSMS",
                 value: true
             );

            migrationBuilder.UpdateData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: "f1d9becb-e1b4-4639-b84f-b98609ba1a23",
                column: "HasSMS",
                value: true
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                 table: "Notifications",
                 keyColumn: "Id",
                 keyValue: "79ef6224-0c7a-4eff-9d59-4c66cd4d7ba1",
                 column: "HasSMS",
                 value: false
             );

            migrationBuilder.UpdateData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: "f1d9becb-e1b4-4639-b84f-b98609ba1a23",
                column: "HasSMS",
                value: false
            );
        }
    }
}
