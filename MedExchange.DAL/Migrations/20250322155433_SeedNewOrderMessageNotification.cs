namespace MedExchange.DAL.Migrations
{
    public partial class SeedNewOrderMessageNotification : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
            table: "Notifications",
            columns: new[] { "Id", "Reason", "Type", "HasSMS", "HasEmail", "IsHighPriority" },
            values: new object[,]
            {
              { "3f7a9b6d-2c4e-4e71-9b12-6f5d3c8a0e21",(int)NotificationReason.InboundOrderMessage, (int)NotificationType.PerUserInPractice, true, true, true },
            });

            migrationBuilder.Sql(@"
                INSERT INTO EntityUserNotifications (Id, NotificationId, EntityUserId, IsSMSEnabled, IsEmailEnabled, CreatedAt, IsDeleted, IsEnabled)
                SELECT 
                    NEWID() AS Id,
                    '3f7a9b6d-2c4e-4e71-9b12-6f5d3c8a0e21' AS NotificationId,
                    eu.Id AS EntityUserId,
                    0 AS IsSMSEnabled,
                    1 AS IsEmailEnabled,
                    GETUTCDATE() AS CreatedAt,
                    0 AS IsDeleted,
                    1 AS IsEnabled
                FROM EntityUsers eu
                WHERE eu.EntityId != '00000000-0000-0000-0000-000000000000';
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DELETE FROM EntityUserNotifications 
                WHERE NotificationId = '3f7a9b6d-2c4e-4e71-9b12-6f5d3c8a0e21';
            ");

            migrationBuilder.DeleteData(
            table: "Notifications",
            keyColumn: "Id",
            keyValues: new object[]
            {
                "3f7a9b6d-2c4e-4e71-9b12-6f5d3c8a0e21",
            });
        }
    }
}
