using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Medora.DAL.Migrations
{
    public partial class ChangeModelTypeToEntityTypeInDueDilligence : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ModelType",
                table: "DueDiligenceVerificationQueues",
                newName: "EntityType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EntityType",
                table: "DueDiligenceVerificationQueues",
                newName: "ModelType");
        }
    }
}
