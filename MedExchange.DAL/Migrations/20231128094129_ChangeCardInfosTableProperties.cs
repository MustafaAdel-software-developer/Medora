using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class ChangeCardInfosTableProperties : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Brand",
                table: "CardInfos");

            migrationBuilder.DropColumn(
                name: "CVV",
                table: "CardInfos");

            migrationBuilder.DropColumn(
                name: "ExpiryMonth",
                table: "CardInfos");

            migrationBuilder.DropColumn(
                name: "ExpiryYear",
                table: "CardInfos");

            migrationBuilder.RenameColumn(
                name: "CardNumber",
                table: "CardInfos",
                newName: "StripeCustomerId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StripeCustomerId",
                table: "CardInfos",
                newName: "CardNumber");

            migrationBuilder.AddColumn<string>(
                name: "Brand",
                table: "CardInfos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CVV",
                table: "CardInfos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ExpiryMonth",
                table: "CardInfos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ExpiryYear",
                table: "CardInfos",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}