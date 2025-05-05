namespace MedExchange.DAL.Migrations
{
    public partial class AddColumnOrderHasNonRefundableItems : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HasNonRefundableItems",
                table: "Orders",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql(@"
                UPDATE o
                SET HasNonRefundableItems = 1
                FROM Orders o
                WHERE EXISTS (
                    SELECT 1
                    FROM OrderBillableItems obi
                    INNER JOIN BillableItems bi ON obi.BillableItemId = bi.Id
                    WHERE obi.OrderId = o.Id AND bi.Classification = 3
                );
            ");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HasNonRefundableItems",
                table: "Orders");

            migrationBuilder.Sql(@"
                UPDATE Orders
                SET HasNonRefundableItems = 0;
            ");
        }
    }
}
