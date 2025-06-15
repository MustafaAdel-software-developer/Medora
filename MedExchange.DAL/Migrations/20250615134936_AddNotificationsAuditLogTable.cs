using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddNotificationsAuditLogTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Classification",
                table: "BillableItemsHistory",
                type: "int",
                nullable: false,
                defaultValue: 1,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "NotificationAuditLog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FromName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FromEmailOrPhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ToType = table.Column<int>(type: "int", nullable: false),
                    ToName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NotificationsType = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    TransmissionError = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MessageTitle = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MessageContents = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: ""),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotificationAuditLog", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NotificationAuditLogRecipientEmailOrPhoneNumber",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmailOrPhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NotificationAuditLogId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotificationAuditLogRecipientEmailOrPhoneNumber", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NotificationAuditLogRecipientEmailOrPhoneNumber_NotificationAuditLog_NotificationAuditLogId",
                        column: x => x.NotificationAuditLogId,
                        principalTable: "NotificationAuditLog",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NotificationAuditLog_MessageTitle",
                table: "NotificationAuditLog",
                column: "MessageTitle");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationAuditLog_NotificationsType",
                table: "NotificationAuditLog",
                column: "NotificationsType");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationAuditLog_Status",
                table: "NotificationAuditLog",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationAuditLogRecipientEmailOrPhoneNumber_NotificationAuditLogId",
                table: "NotificationAuditLogRecipientEmailOrPhoneNumber",
                column: "NotificationAuditLogId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NotificationAuditLogRecipientEmailOrPhoneNumber");

            migrationBuilder.DropTable(
                name: "NotificationAuditLog");

            migrationBuilder.AlterColumn<int>(
                name: "Classification",
                table: "BillableItemsHistory",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 1);
        }
    }
}
