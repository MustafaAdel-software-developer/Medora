using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddedNpisRelations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "IdentifierId",
                table: "NPIs",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_NPIs_IdentifierId",
                table: "NPIs",
                column: "IdentifierId");

            migrationBuilder.AddForeignKey(
                name: "FK_NPIs_Identification_IdentifierId",
                table: "NPIs",
                column: "IdentifierId",
                principalTable: "Identification",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NPIs_Identification_IdentifierId",
                table: "NPIs");

            migrationBuilder.DropIndex(
                name: "IX_NPIs_IdentifierId",
                table: "NPIs");

            migrationBuilder.DropColumn(
                name: "IdentifierId",
                table: "NPIs");
        }
    }
}