using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class SeedingSignedAtInOrdersTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
            UPDATE Orders
            SET SignedAt = CASE 
                               WHEN OrderType = 2
                                   THEN ExistingOrderDate
                               ELSE OrderedDate
                           END
        ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
            UPDATE Orders
            SET SignedAt = NULL
        ");
        }
    }
}
