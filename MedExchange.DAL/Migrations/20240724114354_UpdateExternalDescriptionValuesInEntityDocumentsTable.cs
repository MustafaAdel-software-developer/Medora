using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class UpdateExternalDescriptionValuesInEntityDocumentsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
            @"
            UPDATE EntityDocuments
            SET ExternalDescription = InternalDescription
            WHERE InternalDescription IS NOT NULL
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
