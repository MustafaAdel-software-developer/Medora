namespace MedExchange.DAL.Migrations
{
    public partial class SeedOrderPaymentStatusUpdatedNotification : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Use a new unique GUID for this notification
            const string notificationId = "e13fbb9f-7b3e-4c67-8bfc-17f4578bcccc";

            migrationBuilder.InsertData(
                table: "Notifications",
                columns: new[] { "Id", "Reason", "Type", "HasSMS", "HasEmail", "IsHighPriority" },
                values: new object[,]
                {
                    { notificationId, (int)NotificationReason.OrderPaymentStatusUpdated, (int)NotificationType.PerUserInPractice, false, true, false },
                });

            migrationBuilder.Sql($@"
                INSERT INTO EntityUserNotifications (Id, NotificationId, EntityUserId, IsSMSEnabled, IsEmailEnabled, CreatedAt, IsDeleted, IsEnabled)
                SELECT 
                    NEWID() AS Id,
                    '{notificationId}' AS NotificationId,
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
            const string notificationId = "e13fbb9f-7b3e-4c67-8bfc-17f4578bcccc";

            migrationBuilder.Sql($@"
                DELETE FROM EntityUserNotifications 
                WHERE NotificationId = '{notificationId}';
            ");

            migrationBuilder.DeleteData(
                table: "Notifications",
                keyColumn: "Id",
                keyValues: new object[]
                {
                    notificationId,
                });
        }
    }
}
