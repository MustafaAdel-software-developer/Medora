using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class MOdifieddBillableItemsIndex : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
            name: "IX_BillableItems_EntityId_Hcpcs_Mod1_Mod2_Mod3_Mod4_AttributeType_AttributeTypeValue_IsDeleted",
            table: "BillableItems");

            migrationBuilder.CreateIndex(
            name: "IX_BillableItems_EntityId_Hcpcs_Mod1_Mod2_Mod3_Mod4_AttributeType_AttributeTypeValue_IsDeleted",
            table: "BillableItems",
            columns: new[] { "EntityId", "Hcpcs", "Mod1", "Mod2", "Mod3", "Mod4", "AttributeType", "AttributeTypeValue", "IsDeleted" },
            unique: true,
            filter: "[Hcpcs] IS NOT NULL AND [Mod1] IS NOT NULL AND [Mod2] IS NOT NULL AND [Mod3] IS NOT NULL AND [Mod4] IS NOT NULL AND [AttributeTypeValue] IS NOT NULL AND [IsDeleted] = 0");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
               name: "IX_BillableItems_EntityId_Hcpcs_Mod1_Mod2_Mod3_Mod4_AttributeType_AttributeTypeValue_IsDeleted",
               table: "BillableItems");

            migrationBuilder.CreateIndex(
                name: "IX_BillableItems_EntityId_Hcpcs_Mod1_Mod2_Mod3_Mod4_AttributeType_AttributeTypeValue",
                table: "BillableItems",
                columns: new[] { "EntityId", "Hcpcs", "Mod1", "Mod2", "Mod3", "Mod4", "AttributeType", "AttributeTypeValue" },
                unique: true,
                filter: "[Hcpcs] IS NOT NULL AND [Mod1] IS NOT NULL AND [Mod2] IS NOT NULL AND [Mod3] IS NOT NULL AND [Mod4] IS NOT NULL AND [AttributeTypeValue] IS NOT NULL AND [IsDeleted] IS NOT NULL");
        }
    }
}
