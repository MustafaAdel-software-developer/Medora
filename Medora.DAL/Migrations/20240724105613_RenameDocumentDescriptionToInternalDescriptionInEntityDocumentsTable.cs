using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Medora.DAL.Migrations
{
    public partial class RenameDocumentDescriptionToInternalDescriptionInEntityDocumentsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DocumentDescription",
                table: "EntityDocuments",
                newName: "InternalDescription");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "InternalDescription",
                table: "EntityDocuments",
                newName: "DocumentDescription");
        }
    }
}
