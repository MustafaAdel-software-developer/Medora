using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class DropKeyAndCreatePKAtUserRolesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Roles",
                keyColumn: "Id",
                keyValue: "0ed497a9-3329-4bfe-99b6-ed24da52f0a5");

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Roles",
                keyColumn: "Id",
                keyValue: "2598bae7-4ef4-4964-80c7-8dc157127030");

            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Roles",
                keyColumn: "Id",
                keyValue: "81102d2f-386e-4597-bdcd-d34915348b18");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "identity",
                table: "Roles",
                columns: new[] { "Id", "ConcurrencyStamp", "CreatedAt", "DeletedAt", "IsDeleted", "IsEnabled", "Name", "NormalizedName", "UpdatedAt" },
                values: new object[] { "0ed497a9-3329-4bfe-99b6-ed24da52f0a5", "0465c684-5388-4a74-9ce4-391395bffe78", new DateTime(2023, 10, 19, 13, 6, 24, 12, DateTimeKind.Utc).AddTicks(9748), null, false, true, "SystemAdministrator", "SYSTEMADMINISTRATOR", null });

            migrationBuilder.InsertData(
                schema: "identity",
                table: "Roles",
                columns: new[] { "Id", "ConcurrencyStamp", "CreatedAt", "DeletedAt", "IsDeleted", "IsEnabled", "Name", "NormalizedName", "UpdatedAt" },
                values: new object[] { "2598bae7-4ef4-4964-80c7-8dc157127030", "a66a4af3-f37c-420c-8e2c-74a2dc48550b", new DateTime(2023, 10, 19, 13, 6, 24, 12, DateTimeKind.Utc).AddTicks(9962), null, false, true, "Admin", "ADMIN", null });

            migrationBuilder.InsertData(
                schema: "identity",
                table: "Roles",
                columns: new[] { "Id", "ConcurrencyStamp", "CreatedAt", "DeletedAt", "IsDeleted", "IsEnabled", "Name", "NormalizedName", "UpdatedAt" },
                values: new object[] { "81102d2f-386e-4597-bdcd-d34915348b18", "4cf9aee0-ab58-462d-8f4e-23ba827a0881", new DateTime(2023, 10, 19, 13, 6, 24, 12, DateTimeKind.Utc).AddTicks(9973), null, false, true, "Staff", "STAFF", null });
        }
    }
}