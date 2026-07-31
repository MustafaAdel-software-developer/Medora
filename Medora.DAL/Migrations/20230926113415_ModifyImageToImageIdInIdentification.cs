using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Medora.DAL.Migrations
{
    public partial class ModifyImageToImageIdInIdentification : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SelfieImage",
                table: "Identifications",
                newName: "SelfieImageId");

            migrationBuilder.RenameColumn(
                name: "IdentityImage",
                table: "Identifications",
                newName: "IdentityImageId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SelfieImageId",
                table: "Identifications",
                newName: "SelfieImage");

            migrationBuilder.RenameColumn(
                name: "IdentityImageId",
                table: "Identifications",
                newName: "IdentityImage");
        }
    }
}