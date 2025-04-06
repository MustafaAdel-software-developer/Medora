namespace MedExchange.DAL.Migrations
{
    public partial class AddClassificationColumnToBillableItemsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Classification",
                table: "BillableItems",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.Sql(@"
                UPDATE [BillableItems]
                SET [Classification] = 
                    CASE 
                        WHEN LEFT([Hcpcs], 1) IN ('J', 'Q', 'A') THEN 2
                        ELSE 1
                    END;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Classification",
                table: "BillableItems");
        }
    }
}
