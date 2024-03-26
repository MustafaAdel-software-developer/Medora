using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class RenameOrderResultFilesTableToOrderFiles : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OrderResultFiles_OrderId",
                table: "OrderResultFiles");

            migrationBuilder.RenameTable(
                name: "OrderResultFiles",
                newName: "OrderFiles");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {


            migrationBuilder.RenameTable(
                name: "OrderFiles",
                newName: "OrderResultFiles");

            migrationBuilder.CreateIndex(
                name: "IX_OrderResultFiles_OrderId",
                table: "OrderResultFiles",
                column: "OrderId");
        }
    }
}
