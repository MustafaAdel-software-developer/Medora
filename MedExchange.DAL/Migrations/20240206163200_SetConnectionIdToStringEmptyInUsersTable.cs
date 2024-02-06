using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class SetConnectionIdToStringEmptyInUsersTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                UPDATE [identity].[Users]
                SET [ConnectionId] = ' '
                WHERE [Id] IN('828424f7-62e5-4329-bede-b694d48151d7','77e7bbd9-eb5f-497b-bfa0-bd502380a5c8','66a7bbd9-eb5f-497b-bfa0-bd502380a5c8','936da19b-a839-4a3a-ad58-730025a0bc38')"
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
