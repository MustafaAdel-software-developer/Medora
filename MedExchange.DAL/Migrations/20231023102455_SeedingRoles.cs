using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class SeedingRoles : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "identity",
                table: "Roles",
                columns: new[] { "Id", "ConcurrencyStamp", "CreatedAt", "DeletedAt", "IsDeleted", "IsEnabled", "Name", "NormalizedName", "UpdatedAt" },
                values: new object[] { "2598bae7-4ef4-4964-80c7-8dc157127030", "ad521850-c72a-4c8e-91be-02b98272084f", DateTime.UtcNow, null, false, true, Enum.GetName(typeof(Roles), 2), Enum.GetName(typeof(Roles), 2).ToUpper(), null });

            migrationBuilder.InsertData(
                schema: "identity",
                table: "Roles",
                columns: new[] { "Id", "ConcurrencyStamp", "CreatedAt", "DeletedAt", "IsDeleted", "IsEnabled", "Name", "NormalizedName", "UpdatedAt" },
                values: new object[] { "81102d2f-386e-4597-bdcd-d34915348b18", "a3d470a4-d895-4f26-8f29-fd1163e3fbe7", DateTime.UtcNow, null, false, true, Enum.GetName(typeof(Roles), 3), Enum.GetName(typeof(Roles), 3).ToUpper(), null });

            migrationBuilder.InsertData(
                schema: "identity",
                table: "Roles",
                columns: new[] { "Id", "ConcurrencyStamp", "CreatedAt", "DeletedAt", "IsDeleted", "IsEnabled", "Name", "NormalizedName", "UpdatedAt" },
                values: new object[] { "0ed497a9-3329-4bfe-99b6-ed24da52f0a5", "786894a9-0980-4708-9f7f-db69658d492a", DateTime.UtcNow, null, false, true, Enum.GetName(typeof(Roles), 4), Enum.GetName(typeof(Roles), 4).ToUpper(), null });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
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
    }
}