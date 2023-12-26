using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class SeedingSystemAdminUser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
INSERT INTO [identity].[Users]
    ([Id], [FirstName], [LastName], [IsAdmin], [IsDeleted],[Gender],[DateOfBirth], [CreatedAt],[TwoFactorEnabled],[PhoneNumberConfirmed], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed], [PasswordHash],[LockoutEnabled],[AccessFailedCount])
VALUES
    (N'66a7bbd9-eb5f-497b-bfa0-bd502380a5c8', N'System', N'Admin', 1, 0,0,CAST(N'1980-12-26T17:01:41.8318177' AS DateTime2), CAST(N'2023-12-26T17:01:41.8318177' AS DateTime2),0,1 ,N'SystemAdmin123', N'SYSTEMADMIN123', N'systemadmin@medx.com', N'SYSTEMADMIN@MEDX.COM', 1 ,'AQAAAAEAACcQAAAAENW8yM7PDDGSLVfI/zdnn/t4hilCWKMFhF4mv6fAgiGG9eOeiAMU72zEMBEToVQW6w==',1,0)


GO
INSERT INTO [identity].[UserRoles]
    ([UserId], [RoleId], [CreatedAt], [DeletedAt], [EntityId], [IsDeleted], [IsEnabled], [UpdatedAt])
VALUES
    (N'66a7bbd9-eb5f-497b-bfa0-bd502380a5c8', N'2598bae7-4ef4-4964-80c7-8dc157127030', CAST(N'2023-12-26T17:43:35.8093713' AS DateTime2), NULL, N'00000000-0000-0000-0000-000000000000', 0, 1, NULL)



");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
