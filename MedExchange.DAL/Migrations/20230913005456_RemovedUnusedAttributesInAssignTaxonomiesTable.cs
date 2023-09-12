using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class RemovedUnusedAttributesInAssignTaxonomiesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssignTaxonomies");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AssignTaxonomies",
                columns: table => new
                {
                    ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TaxonomyId = table.Column<int>(type: "int", nullable: false),
                    EntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EntityUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    StateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    LicenseNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModelType = table.Column<int>(type: "int", nullable: false),
                    NPI = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssignTaxonomies", x => new { x.ModelId, x.TaxonomyId });
                    table.ForeignKey(
                        name: "FK_AssignTaxonomies_Entity_EntityId",
                        column: x => x.EntityId,
                        principalTable: "Entity",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AssignTaxonomies_EntityUsers_EntityUserId",
                        column: x => x.EntityUserId,
                        principalTable: "EntityUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AssignTaxonomies_States_StateId",
                        column: x => x.StateId,
                        principalTable: "States",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssignTaxonomies_Taxonomies_TaxonomyId",
                        column: x => x.TaxonomyId,
                        principalTable: "Taxonomies",
                        principalColumn: "TaxonomyId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssignTaxonomies_EntityId",
                table: "AssignTaxonomies",
                column: "EntityId");

            migrationBuilder.CreateIndex(
                name: "IX_AssignTaxonomies_EntityUserId",
                table: "AssignTaxonomies",
                column: "EntityUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AssignTaxonomies_StateId",
                table: "AssignTaxonomies",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_AssignTaxonomies_TaxonomyId",
                table: "AssignTaxonomies",
                column: "TaxonomyId");
        }
    }
}