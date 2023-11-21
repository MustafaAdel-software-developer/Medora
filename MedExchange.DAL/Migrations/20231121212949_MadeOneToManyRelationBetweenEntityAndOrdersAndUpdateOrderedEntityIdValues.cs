using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class MadeOneToManyRelationBetweenEntityAndOrdersAndUpdateOrderedEntityIdValues : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "OrderedEntityId",
                table: "Orders",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderedEntityId",
                table: "Orders",
                column: "OrderedEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Entity_OrderedEntityId",
                table: "Orders",
                column: "OrderedEntityId",
                principalTable: "Entity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.Sql(@"
            UPDATE [Orders]
            SET [OrderedEntityId] = '537dae77-d4cb-444c-a574-08dbd96ef218'
            WHERE [Id] IN (
                '65606de4-4056-4dbd-ffc4-08dbd96a444d',
                '54613f5f-9715-451d-ffc5-08dbd96a444d',
                '52527211-1722-4a3a-ffc6-08dbd96a444d'
               );
             ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Entity_OrderedEntityId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_OrderedEntityId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "OrderedEntityId",
                table: "Orders");
        }
    }
}