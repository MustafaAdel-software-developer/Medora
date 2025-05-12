namespace MedExchange.DAL.Migrations
{
    public partial class AddBillableItemsHistoryTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
               name: "BillableItemsHistory",
               columns: table => new
               {
                   Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                   BillableItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                   ShortDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                   LongDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                   Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                   Hcpcs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                   Mod1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                   Mod2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                   Mod3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                   Mod4 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                   AttributeType = table.Column<int>(type: "int", nullable: false),
                   AttributeTypeValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                   ChargeAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                   Classification = table.Column<int>(type: "int", nullable: false,defaultValue:1),
                   DefaultUnits = table.Column<int>(type: "int", nullable: false),
                   EntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                   CptCodeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                   IsCurrent = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                   Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                   CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                   UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                   DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                   IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                   IsEnabled = table.Column<bool>(type: "bit", nullable: false)
               },
               constraints: table =>
               {
                   table.PrimaryKey("PK_BillableItemsHistory", x => x.Id);
                   table.ForeignKey(
                       name: "FK_BillableItemsHistory_BillableItems_BillableItemId",
                       column: x => x.BillableItemId,
                       principalTable: "BillableItems",
                       principalColumn: "Id",
                       onDelete: ReferentialAction.Restrict);
               });

            migrationBuilder.CreateIndex(
                name: "IX_BillableItemsHistory_BillableItemId",
                table: "BillableItemsHistory",
                column: "BillableItemId");

            migrationBuilder.CreateIndex(
              name: "IX_BillableItemsHistory_IsCurrent",
              table: "BillableItemsHistory",
              column: "IsCurrent");

            migrationBuilder.Sql(@"
                INSERT INTO BillableItemsHistory (
                    Id,
                    BillableItemId,
                    ShortDescription,
                    LongDescription,
                    Description,
                    Hcpcs,
                    Mod1,
                    Mod2,
                    Mod3,
                    Mod4,
                    AttributeType,
                    AttributeTypeValue,
                    ChargeAmount,
                    DefaultUnits,
                    EntityId,
                    Classification,
                    CptCodeId,
                    IsCurrent,
                    Name,
                    CreatedAt,
                    UpdatedAt,
                    DeletedAt,
                    IsDeleted,
                    IsEnabled
                )
                SELECT
                    NEWID(),
                    Id,
                    ShortDescription,
                    LongDescription,
                    Description,
                    Hcpcs,
                    Mod1,
                    Mod2,
                    Mod3,
                    Mod4,
                    AttributeType,
                    AttributeTypeValue,
                    ChargeAmount,
                    DefaultUnits,
                    EntityId,
                    Classification,
                    CptCodeId,
                    1,
                    Name,
                    CreatedAt,
                    UpdatedAt,
                    DeletedAt,
                    IsDeleted,
                    IsEnabled
                FROM BillableItems
            ");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderBillableItems_BillableItems_BillableItemId",
                table: "OrderBillableItems");

            migrationBuilder.AddColumn<Guid>(
                name: "BillableItemsId",
                table: "OrderBillableItems",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.Sql(@"
                UPDATE OrderBillableItems
                SET BillableItemsId = BillableItemId
            ");

            migrationBuilder.RenameColumn(
                name: "BillableItemId",
                table: "OrderBillableItems",
                newName: "BillableItemHistoryId");

            migrationBuilder.Sql(@"
                UPDATE obi
                SET obi.BillableItemHistoryId = bih.Id
                FROM OrderBillableItems obi
                INNER JOIN BillableItemsHistory bih ON obi.BillableItemsId = bih.BillableItemId
            ");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderBillableItems_BillableItemsHistory_BillableItemHistoryId",
                table: "OrderBillableItems",
                column: "BillableItemHistoryId",
                principalTable: "BillableItemsHistory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.DropColumn(
                name: "BillableItemsId",
                table: "OrderBillableItems");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
        name: "FK_OrderBillableItems_BillableItemsHistory_BillableItemHistoryId",
        table: "OrderBillableItems");

            migrationBuilder.AddColumn<Guid>(
                name: "BillableItemsId",
                table: "OrderBillableItems",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.Sql(@"
        UPDATE OrderBillableItems
        SET BillableItemsId = BillableItemHistoryId
    ");

            migrationBuilder.RenameColumn(
                name: "BillableItemHistoryId",
                table: "OrderBillableItems",
                newName: "BillableItemId");

            migrationBuilder.Sql(@"
        UPDATE obi
        SET obi.BillableItemId = bih.BillableItemId
        FROM OrderBillableItems obi
        INNER JOIN BillableItemsHistory bih ON obi.BillableItemId = bih.Id
    ");

            migrationBuilder.DropColumn(
                name: "BillableItemsId",
                table: "OrderBillableItems");

            migrationBuilder.DropTable(
                name: "BillableItemsHistory");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderBillableItems_BillableItems_BillableItemId",
                table: "OrderBillableItems",
                column: "BillableItemId",
                principalTable: "BillableItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
