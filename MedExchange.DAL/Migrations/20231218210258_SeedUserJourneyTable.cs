using Microsoft.EntityFrameworkCore.Migrations;
#nullable disable
namespace MedExchange.DAL.Migrations
{
    public partial class SeedUserJourneyTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
GO
INSERT [UserJourney] ([Id], [UserId], [EntityId], [ActionStatus], [CreatedAt]) 
VALUES (N'f8a593e0-b73c-4b72-a188-05311f4ff04f', N'828424f7-62e5-4329-bede-b694d48151d7', N'e4aef9b7-0aea-4017-15dc-08dbd959986b', 1, CAST(N'2023-10-30 15:35:03.8553462' AS DateTime2))
GO
INSERT [UserJourney] ([Id], [UserId], [EntityId], [ActionStatus], [CreatedAt])
VALUES (N'467b47f7-5e1a-4fed-9424-14a8933ca1a4', N'828424f7-62e5-4329-bede-b694d48151d7', N'e4aef9b7-0aea-4017-15dc-08dbd959986b', 2, CAST(N'2023-10-30 15:36:03.8553462' AS DateTime2))
GO


INSERT [UserJourney] ([Id], [UserId], [EntityId], [ActionStatus], [CreatedAt]) 
VALUES (N'f7a593e0-b73c-4b72-a188-05311f4ff04f', N'828424f7-62e5-4329-bede-b694d48151d7', N'054e7434-255d-47c6-5bb3-08dbd95c0724', 1, CAST(N'2023-10-30 15:37:03.8553462' AS DateTime2))
GO
INSERT [UserJourney] ([Id], [UserId], [EntityId], [ActionStatus], [CreatedAt])
VALUES (N'267b47f7-5e1a-4fed-9424-14a8933ca1a4', N'828424f7-62e5-4329-bede-b694d48151d7', N'054e7434-255d-47c6-5bb3-08dbd95c0724', 2, CAST(N'2023-10-30 15:38:03.8553462' AS DateTime2))
GO


INSERT [UserJourney] ([Id], [UserId], [EntityId], [ActionStatus], [CreatedAt]) 
VALUES (N'f6a593e0-b73c-4b72-a188-05311f4ff04f', N'77e7bbd9-eb5f-497b-bfa0-bd502380a5c8', N'537dae77-d4cb-444c-a574-08dbd96ef218', 1, CAST(N'2023-10-30 15:39:03.8553462' AS DateTime2))
GO
INSERT [UserJourney] ([Id], [UserId], [EntityId], [ActionStatus], [CreatedAt])
VALUES (N'367b47f7-5e1a-4fed-9424-14a8933ca1a4', N'77e7bbd9-eb5f-497b-bfa0-bd502380a5c8', N'537dae77-d4cb-444c-a574-08dbd96ef218', 2, CAST(N'2023-10-30 15:40:03.8553462' AS DateTime2))
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
