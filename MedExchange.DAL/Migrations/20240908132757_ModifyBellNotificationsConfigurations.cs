using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class ModifyBellNotificationsConfigurations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
            name: "FK_Notifications_Orders_OrderId",
            table: "BellNotifications");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_OrderId",
                table: "BellNotifications");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Notifications",
                table: "BellNotifications");
            
            migrationBuilder.AddForeignKey(
            name: "FK_BellNotifications_Orders_OrderId",
            table: "BellNotifications",
            column: "OrderId",
            principalTable: "Orders",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
            
            migrationBuilder.AddPrimaryKey(
                name: "PK_BellNotifications",
                table: "BellNotifications",
                column:"Id");

            migrationBuilder.CreateIndex(
                name: "IX_BellNotifications_OrderId",
                table: "BellNotifications",
                column: "OrderId",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
            name: "FK_BellNotifications_Orders_OrderId",
            table: "BellNotifications");
            
            migrationBuilder.DropPrimaryKey(
            name: "PK_BellNotifications",
            table: "BellNotifications");

            migrationBuilder.DropIndex(
            name: "IX_BellNotifications_OrderId",
            table: "BellNotifications");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_OrderId",
                table: "Notifications",
                column: "OrderId",
                unique: true);

            migrationBuilder.AddForeignKey(
       name: "FK_Notifications_Orders_OrderId",
       table: "BellNotifications",
       column: "OrderId",
       principalTable: "Orders",
       principalColumn: "Id",
       onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Notifications",
                table: "BellNotifications",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_OrderId",
                table: "BellNotifications",
                column: "OrderId",
                unique: true);
        }
    }
}
