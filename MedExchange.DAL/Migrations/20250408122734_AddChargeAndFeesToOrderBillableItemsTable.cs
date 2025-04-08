using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddChargeAndFeesToOrderBillableItemsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "UnitCharged",
                table: "OrderBillableItems",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "UnitPrice",
                table: "OrderBillableItems",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.Sql(@"
                BEGIN TRANSACTION;

                ;WITH ItemPrices AS (
                    SELECT
                        obi.Id,
                        obi.OrderId,
                        bi.ChargeAmount,
                        obi.BillableItemUnits,
                        ItemPriceTotal = bi.ChargeAmount * obi.BillableItemUnits
                    FROM OrderBillableItems obi
                    JOIN BillableItems bi ON obi.BillableItemId = bi.Id
                ),
                OrderPriceTotals AS (
                    SELECT
                        ip.OrderId,
                        SUM(ip.ItemPriceTotal) AS TotalItemsPrice
                    FROM ItemPrices ip
                    GROUP BY ip.OrderId
                ),
                FeePercentages AS (
                    SELECT
                        o.Id AS OrderId,
                        o.Charge AS TotalOrderCharge,
                        opt.TotalItemsPrice,
                        -- Fee% = (TotalOrderCharge - TotalItemsPrice) / TotalItemsPrice
                        AppliedFeePercentage = 
                            CASE 
                                WHEN opt.TotalItemsPrice = 0 THEN 0
                                ELSE (o.Charge - opt.TotalItemsPrice) / opt.TotalItemsPrice
                            END
                    FROM Orders o
                    JOIN OrderPriceTotals opt ON o.Id = opt.OrderId
                ),
                UpdatedCharges AS (
                    SELECT 
                        ip.Id,
                        NewUnitPrice = ROUND(ip.ChargeAmount, 2),
                        NewUnitCharged = ROUND(ip.ChargeAmount * (1 + fp.AppliedFeePercentage), 2)
                    FROM ItemPrices ip
                    JOIN FeePercentages fp ON ip.OrderId = fp.OrderId
                )
                UPDATE obi
                SET 
                    UnitPrice = uc.NewUnitPrice,
                    UnitCharged = uc.NewUnitCharged
                FROM OrderBillableItems obi
                JOIN UpdatedCharges uc ON obi.Id = uc.Id;

                COMMIT;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UnitCharged",
                table: "OrderBillableItems");

            migrationBuilder.DropColumn(
                name: "UnitPrice",
                table: "OrderBillableItems");
        }
    }
}
