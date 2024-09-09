using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class SeedProviderNotification : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           migrationBuilder.InsertData(
           table: "Notifications",
           columns: new[] { "Id", "Reason", "Type", "HasSMS", "HasEmail", "IsHighPriority" },
           values: new object[,]
           {
              { "ccc12a57-5af1-4124-b06a-4bc3cdd1ee64",(int)NotificationReason.ProviderVerified, (int)NotificationType.PerProvider, false, true, false },
              { "a27f48d2-02c8-447e-894f-6557bb382fd0",(int)NotificationReason.ProviderDeclined, (int)NotificationType.PerProvider, false, true, false },
           });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
