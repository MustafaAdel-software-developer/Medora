using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddOrdersTrackingNumberTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OrdersTrackingNumber",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderTrackingNumberId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdersTrackingNumber", x => x.Id);
                }
            );

            migrationBuilder.Sql(@"
                INSERT INTO OrdersTrackingNumber 
                    (Id, OrderTrackingNumberId, Name, CreatedAt, UpdatedAt, DeletedAt, IsDeleted, IsEnabled)
                SELECT 
                    NEWID(),  
                    MAX(OrderTrackingNumber),  
                    'Generated Order Tracking', 
                    GETDATE(), 
                    GETDATE(), 
                    NULL, 
                    0, 
                    1
                FROM Orders;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrdersTrackingNumber");
        }
    }
}
