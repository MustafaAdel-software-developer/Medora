using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class UpdateSecurityStampToAdminInUsers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                UPDATE [identity].[Users] 
                SET [SecurityStamp] = 'DQRDO7JTY2FIYVHA2Q34L26YGXFTK3WM'
                WHERE [Id] = '66a7bbd9-eb5f-497b-bfa0-bd502380a5c8'"
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
