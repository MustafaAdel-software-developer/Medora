using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class UpdateMinFeesAndMaxFeesInSeedeDataInServicesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                UPDATE [Services] 
                SET [MinFees] = 20, [MaxFees]= 200
                WHERE [Id] IN('059f2dbd-d7be-4e53-ce9e-08dbd965eaa7','4eda22f3-2ee6-4478-ce9f-08dbd965eaa7')"
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
