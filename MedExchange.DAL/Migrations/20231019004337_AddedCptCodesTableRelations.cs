using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddedCptCodesTableRelations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CptCodeId",
                table: "Services",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Services_CptCodeId",
                table: "Services",
                column: "CptCodeId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Services_CptCodes_CptCodeId",
                table: "Services",
                column: "CptCodeId",
                principalTable: "CptCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Services_CptCodes_CptCodeId",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_Services_CptCodeId",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "CptCodeId",
                table: "Services");
        }
    }
}