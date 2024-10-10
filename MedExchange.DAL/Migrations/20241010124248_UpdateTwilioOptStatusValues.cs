using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class UpdateTwilioOptStatusValues : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
        "UPDATE [identity].[Users] SET TwilioOptStatus = ReceiveSmsMessages"
    );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
