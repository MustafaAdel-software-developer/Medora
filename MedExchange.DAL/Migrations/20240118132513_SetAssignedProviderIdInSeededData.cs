using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class SetAssignedProviderIdInSeededData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                    UPDATE [Orders] 
                    SET 
                        [AssignedProviderId] = 
                            CASE 
                                WHEN [Id] = '65606de4-4056-4dbd-ffc4-08dbd96a444d' THEN N'77e7bbd9-eb5f-497b-bfa0-bd502380a5c8'
                                WHEN [Id] = '54613f5f-9715-451d-ffc5-08dbd96a444d' THEN N'77e7bbd9-eb5f-497b-bfa0-bd502380a5c8'
                                WHEN [Id] = '52527211-1722-4a3a-ffc6-08dbd96a444d' THEN N'77e7bbd9-eb5f-497b-bfa0-bd502380a5c8'
                            END
                    WHERE [Id] IN ('65606de4-4056-4dbd-ffc4-08dbd96a444d', '54613f5f-9715-451d-ffc5-08dbd96a444d','52527211-1722-4a3a-ffc6-08dbd96a444d')"
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
