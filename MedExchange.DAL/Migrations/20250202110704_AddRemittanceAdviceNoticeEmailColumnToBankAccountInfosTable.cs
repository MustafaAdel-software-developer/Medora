using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddRemittanceAdviceNoticeEmailColumnToBankAccountInfosTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RemittanceAdviceNoticeEmail",
                table: "BankAccountInfos",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RemittanceAdviceNoticeEmail",
                table: "BankAccountInfos");
        }
    }
}
