using Microsoft.EntityFrameworkCore.Migrations;

namespace MedExchange.DAL.Migrations
{
    public partial class AlterColumnOrdersTrackingNumberToLong : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Step 1: Compute max and add identity column starting from max + 1 (should be 100001)
            migrationBuilder.Sql(@"
                DELETE FROM OrdersTrackingNumber;

                DECLARE @maxVal BIGINT = (
                    SELECT ISNULL(MAX(CAST(OrderTrackingNumber AS BIGINT)), 10000) + 1
                    FROM Orders
                );

                DECLARE @sql NVARCHAR(MAX) = '
                    ALTER TABLE OrdersTrackingNumber
                    ADD NewOrderTrackingNumberId BIGINT IDENTITY(' + CAST(@maxVal AS NVARCHAR) + ', 1)';

                EXEC sp_executesql @sql;
            ");

            // Step 3: Drop old OrderTrackingNumberId
            migrationBuilder.DropColumn(
                name: "OrderTrackingNumberId",
                table: "OrdersTrackingNumber");

            // Step 4: Rename new identity column
            migrationBuilder.Sql(@"
                EXEC sp_rename 'OrdersTrackingNumber.NewOrderTrackingNumberId', 'OrderTrackingNumberId', 'COLUMN';
            ");

            // Step 5: Alter CreatedAt to have default GETUTCDATE
            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "OrdersTrackingNumber",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.Sql(@"
                UPDATE OrdersTrackingNumber
                SET CreatedAt = GETUTCDATE()
                WHERE CreatedAt IS NULL OR CreatedAt = '0001-01-01 00:00:00.0000000';
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER TABLE OrdersTrackingNumber DROP COLUMN OrderTrackingNumberId;

                ALTER TABLE OrdersTrackingNumber ADD OrderTrackingNumberId NVARCHAR(MAX) NULL;
            ");
        }
    }
}
