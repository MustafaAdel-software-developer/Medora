using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class SeedNotificationData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
            table: "Notifications",
            columns: new[] { "Id", "Reason", "Type", "HasSMS", "HasEmail", "IsHighPriority" },
            values: new object[,]
            {
              { "14e497a9-c496-4445-a5fd-f0b75836a3fa",(int)NotificationReason.PracticeVerified, (int)NotificationType.PerOwner, false, true, false },
              { "22de5e9a-c9ae-40aa-9651-fea342ea94cc",(int)NotificationReason.PracticeDeclined, (int)NotificationType.PerOwner, false, true, false },
              { "b5846060-25bf-4664-9a64-7850e5e0ecd1",(int)NotificationReason.PracticeEnabled, (int)NotificationType.PerOwner, false, true, false },
              { "975dbd04-8fac-43f8-a643-21f05751cba3",(int)NotificationReason.PracticeDisabled, (int)NotificationType.PerOwner, false, true, false },
              { "f1d9becb-e1b4-4639-b84f-b98609ba1a23",(int)NotificationReason.OrderCancellation, (int)NotificationType.PerUserInPractice, false, true, true },
              { "eafeb749-da5a-41a3-a7a6-ba1e59203584",(int)NotificationReason.JoinRequestApproval, (int)NotificationType.PerUser, false, true, false },
              { "8c1c5659-feb8-4be0-bdbb-54c8639a5949",(int)NotificationReason.JoinRequestDenial, (int)NotificationType.PerUser, false, true, false },
              { "79ef6224-0c7a-4eff-9d59-4c66cd4d7ba1",(int)NotificationReason.InboundOrders, (int)NotificationType.PerUserInPractice, false, true, true },
              { "d48ecfe0-8bb6-4eeb-a987-ec64575cb221",(int)NotificationReason.ScheduledOrders, (int)NotificationType.PerProviderInPractice, true, true, true },
              { "7a09be8c-b053-482f-857c-eb30be0c7816",(int)NotificationReason.AssignNewOrders, (int)NotificationType.PerProviderInPractice, true, true, true },
              { "e2f7d5d1-579e-4ae0-804f-90de0c74a506",(int)NotificationReason.PendingOrdersReminder, (int)NotificationType.PerUserInPractice, false, true, false },
              { "5f13a1ec-7498-47ac-94c3-1c4706fc1e10",(int)NotificationReason.SetupNewPractice, (int)NotificationType.PerSystemAdmin, false, true, true },
              { "48e15b52-2918-444a-b588-2c265a4c919f",(int)NotificationReason.ValidationRequests, (int)NotificationType.PerSystemAdmin, false, true, true },
              { "df35aa5f-f3d9-4e72-b341-c6cb7776d498",(int)NotificationReason.InactivePractices, (int)NotificationType.PerSystemAdmin, false, true, false },
              { "7deb5e68-d36d-4dca-8d44-d899d4f5f15c",(int)NotificationReason.FinalizedOrders, (int)NotificationType.PerSystemAdmin, false, true, true },
            });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
            table: "Notifications",
            keyColumn: "Id",
            keyValues: new object[]
            {
                "14e497a9-c496-4445-a5fd-f0b75836a3fa",
                "22de5e9a-c9ae-40aa-9651-fea342ea94cc",
                "b5846060-25bf-4664-9a64-7850e5e0ecd1",
                "975dbd04-8fac-43f8-a643-21f05751cba3",
                "f1d9becb-e1b4-4639-b84f-b98609ba1a23",
                "eafeb749-da5a-41a3-a7a6-ba1e59203584",
                "8c1c5659-feb8-4be0-bdbb-54c8639a5949",
                "79ef6224-0c7a-4eff-9d59-4c66cd4d7ba1",
                "d48ecfe0-8bb6-4eeb-a987-ec64575cb221",
                "7a09be8c-b053-482f-857c-eb30be0c7816",
                "e2f7d5d1-579e-4ae0-804f-90de0c74a506",
                "5f13a1ec-7498-47ac-94c3-1c4706fc1e10",
                "48e15b52-2918-444a-b588-2c265a4c919f",
                "df35aa5f-f3d9-4e72-b341-c6cb7776d498",
                "7deb5e68-d36d-4dca-8d44-d899d4f5f15c"
            });
        }
    }
}
