using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddValuesToApplicationUserInIdentificationTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                UPDATE [Identifications] 
                SET [ApplicationUserId] = '828424f7-62e5-4329-bede-b694d48151d7'
                WHERE [Id] IN('186e7f15-2341-4257-7398-08dbd95998a6','2a5684ec-5dca-4e28-1889-08dbd95c075f')"
                );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
