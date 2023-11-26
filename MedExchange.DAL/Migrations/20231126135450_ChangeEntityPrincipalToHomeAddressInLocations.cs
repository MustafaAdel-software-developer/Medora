using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class ChangeEntityPrincipalToHomeAddressInLocations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql
                (
                "UPDATE [Locations] SET [Name] = N'Home Address' WHERE Id IN('dcc79ce2-223d-472d-d89c-08dbd95c073c','4a8e0bd5-055c-4faa-06df-08dbd96ef21d')"
                );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}