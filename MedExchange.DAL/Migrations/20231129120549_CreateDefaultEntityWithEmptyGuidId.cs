using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class CreateDefaultEntityWithEmptyGuidId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"INSERT INTO [Entity]
                        ([Id], [DoingBusinessAsName], [IsApproved], [EntityType], [Name], [CreatedAt], [UpdatedAt], [DeletedAt], [IsDeleted], [EntityPrincipalAddressId], [IsEnabled], [IsRenderingEnabled], [RegisteredAgentAddressId], [TechnicalSupportEmail], [TechnicalSupportName], [TechnicalSupportPhoneNumber], [Description], [EntityImage])
                        VALUES
                        (N'00000000-0000-0000-0000-000000000000', NULL, 0, 2, NULL, CAST(N'2023-11-29T15:05:03.5517060' AS DateTime2), NULL, NULL, 0, N'00000000-0000-0000-0000-000000000000', 0, 0, NULL, NULL, NULL, NULL, NULL, NULL)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DELETE FROM [Entity] WHERE [Id] = N'00000000-0000-0000-0000-000000000000'");
        }
    }
}