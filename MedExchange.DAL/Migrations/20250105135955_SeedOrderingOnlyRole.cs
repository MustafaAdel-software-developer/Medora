using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class SeedOrderingOnlyRole : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "identity",
                table: "Roles",
                columns: new[] { "Id", "ConcurrencyStamp", "CreatedAt", "DeletedAt", "IsDeleted", "IsEnabled", "Name", "NormalizedName", "UpdatedAt" },
                values: new object[] { "e374a62b-9e7a-41b7-b0e7-9b684f5d0198", "5cba11e8-d485-48d7-b59c-d5e12c8b1349", DateTime.UtcNow, null, false, true, Enum.GetName(typeof(Roles), 5), Enum.GetName(typeof(Roles), 5).ToUpper(), null });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "identity",
                table: "Roles",
                keyColumn: "Id",
                keyValue: "e374a62b-9e7a-41b7-b0e7-9b684f5d0198");
        }
    }
}
