using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddBillableItemsTableWithRelations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BillableItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShortDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LongDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Hcpcs = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Mod1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Mod2 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Mod3 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Mod4 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AttributeType = table.Column<int>(type: "int", nullable: false),
                    AttributeTypeValue = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ChargeAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DefaultUnits = table.Column<int>(type: "int", nullable: false),
                    EntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CptCodeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BillableItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BillableItems_CptCodes_CptCodeId",
                        column: x => x.CptCodeId,
                        principalTable: "CptCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BillableItems_Entity_EntityId",
                        column: x => x.EntityId,
                        principalTable: "Entity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BillableItems_CptCodeId",
                table: "BillableItems",
                column: "CptCodeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BillableItems_EntityId_Hcpcs_Mod1_Mod2_Mod3_Mod4_AttributeType_AttributeTypeValue",
                table: "BillableItems",
                columns: new[] { "EntityId", "Hcpcs", "Mod1", "Mod2", "Mod3", "Mod4", "AttributeType", "AttributeTypeValue" },
                unique: true,
                filter: "[Hcpcs] IS NOT NULL AND [Mod1] IS NOT NULL AND [Mod2] IS NOT NULL AND [Mod3] IS NOT NULL AND [Mod4] IS NOT NULL AND [AttributeTypeValue] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BillableItems");
        }
    }
}
