using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class RenameReceiveSmsMessagesInPatientsTableToTwilioOptedIn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TwilioOptStatus",
                schema: "identity",
                table: "Users",
                newName: "TwilioOptedIn");

            migrationBuilder.RenameColumn(
                name: "ReceiveSmsMessages",
                table: "Patients",
                newName: "TwilioOptedIn");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TwilioOptedIn",
                schema: "identity",
                table: "Users",
                newName: "TwilioOptStatus");

            migrationBuilder.RenameColumn(
                name: "TwilioOptedIn",
                table: "Patients",
                newName: "ReceiveSmsMessages");
        }
    }
}
