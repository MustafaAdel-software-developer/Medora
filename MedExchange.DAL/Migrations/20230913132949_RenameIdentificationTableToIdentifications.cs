using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class RenameIdentificationTableToIdentifications : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssignTaxonomies_Identification_IdentifierId",
                table: "AssignTaxonomies");

            migrationBuilder.DropForeignKey(
                name: "FK_DueDiligenceVerificationQueues_Identification_IdentificationId",
                table: "DueDiligenceVerificationQueues");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicalLicenses_Identification_IdentifierId",
                table: "MedicalLicenses");

            migrationBuilder.DropForeignKey(
                name: "FK_NPIs_Identification_IdentifierId",
                table: "NPIs");

            migrationBuilder.DropTable(
                name: "Identification");

            migrationBuilder.CreateTable(
                name: "Identifications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModelType = table.Column<int>(type: "int", nullable: false),
                    ModelId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TaxID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SSN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    EntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Identifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Identifications_Entity_EntityId",
                        column: x => x.EntityId,
                        principalTable: "Entity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Identifications_Users_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Identifications_EntityId",
                table: "Identifications",
                column: "EntityId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AssignTaxonomies_Identifications_IdentifierId",
                table: "AssignTaxonomies",
                column: "IdentifierId",
                principalTable: "Identifications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DueDiligenceVerificationQueues_Identifications_IdentificationId",
                table: "DueDiligenceVerificationQueues",
                column: "IdentificationId",
                principalTable: "Identifications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalLicenses_Identifications_IdentifierId",
                table: "MedicalLicenses",
                column: "IdentifierId",
                principalTable: "Identifications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NPIs_Identifications_IdentifierId",
                table: "NPIs",
                column: "IdentifierId",
                principalTable: "Identifications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssignTaxonomies_Identifications_IdentifierId",
                table: "AssignTaxonomies");

            migrationBuilder.DropForeignKey(
                name: "FK_DueDiligenceVerificationQueues_Identifications_IdentificationId",
                table: "DueDiligenceVerificationQueues");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicalLicenses_Identifications_IdentifierId",
                table: "MedicalLicenses");

            migrationBuilder.DropForeignKey(
                name: "FK_NPIs_Identifications_IdentifierId",
                table: "NPIs");

            migrationBuilder.DropTable(
                name: "Identifications");

            migrationBuilder.CreateTable(
                name: "Identification",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    EntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    ModelId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModelType = table.Column<int>(type: "int", nullable: false),
                    SSN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TaxID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Identification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Identification_Entity_EntityId",
                        column: x => x.EntityId,
                        principalTable: "Entity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Identification_Users_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalSchema: "identity",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Identification_EntityId",
                table: "Identification",
                column: "EntityId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AssignTaxonomies_Identification_IdentifierId",
                table: "AssignTaxonomies",
                column: "IdentifierId",
                principalTable: "Identification",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DueDiligenceVerificationQueues_Identification_IdentificationId",
                table: "DueDiligenceVerificationQueues",
                column: "IdentificationId",
                principalTable: "Identification",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalLicenses_Identification_IdentifierId",
                table: "MedicalLicenses",
                column: "IdentifierId",
                principalTable: "Identification",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NPIs_Identification_IdentifierId",
                table: "NPIs",
                column: "IdentifierId",
                principalTable: "Identification",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}