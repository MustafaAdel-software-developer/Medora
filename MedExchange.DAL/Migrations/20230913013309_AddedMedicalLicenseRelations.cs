using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddedMedicalLicenseRelations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "IdentifierId",
                table: "MedicalLicenses",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "StateId",
                table: "MedicalLicenses",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_MedicalLicenses_IdentifierId",
                table: "MedicalLicenses",
                column: "IdentifierId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalLicenses_StateId",
                table: "MedicalLicenses",
                column: "StateId");

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalLicenses_Identification_IdentifierId",
                table: "MedicalLicenses",
                column: "IdentifierId",
                principalTable: "Identification",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalLicenses_States_StateId",
                table: "MedicalLicenses",
                column: "StateId",
                principalTable: "States",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MedicalLicenses_Identification_IdentifierId",
                table: "MedicalLicenses");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicalLicenses_States_StateId",
                table: "MedicalLicenses");

            migrationBuilder.DropIndex(
                name: "IX_MedicalLicenses_IdentifierId",
                table: "MedicalLicenses");

            migrationBuilder.DropIndex(
                name: "IX_MedicalLicenses_StateId",
                table: "MedicalLicenses");

            migrationBuilder.DropColumn(
                name: "IdentifierId",
                table: "MedicalLicenses");

            migrationBuilder.DropColumn(
                name: "StateId",
                table: "MedicalLicenses");
        }
    }
}