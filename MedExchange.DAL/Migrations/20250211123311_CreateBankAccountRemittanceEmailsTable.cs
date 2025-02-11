using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class CreateBankAccountRemittanceEmailsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BankAccountRemittanceEmails",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BankAccountInfoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankAccountRemittanceEmail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BankAccountRemittanceEmail_BankAccountInfos_BankAccountInfoId",
                        column: x => x.BankAccountInfoId,
                        principalTable: "BankAccountInfos",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BankAccountRemittanceEmail_BankAccountInfosId",
                table: "BankAccountRemittanceEmails",
                column: "BankAccountInfoId");

            // Migrate existing data from BankAccountInfos.RemittanceAdviceEmail to the new table
            migrationBuilder.Sql(@"
                INSERT INTO BankAccountRemittanceEmails (Id, BankAccountInfoId, Email, CreatedAt, IsDeleted, IsEnabled)
                SELECT NEWID(), Id, RemittanceAdviceNoticeEmail, GETDATE(), 0, 1
                FROM BankAccountInfos
                WHERE RemittanceAdviceNoticeEmail IS NOT NULL AND IsDeleted = 0
            ");

            // Remove the old column from BankAccountInfos
            migrationBuilder.DropColumn(
              name: "RemittanceAdviceNoticeEmail",
              table: "BankAccountInfos");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Re-add the old column to BankAccountInfos
            migrationBuilder.AddColumn<string>(
              name: "RemittanceAdviceNoticeEmail",
              table: "BankAccountInfos",
              type: "nvarchar(max)",
              nullable: true);

            migrationBuilder.DropTable(
                name: "BankAccountRemittanceEmails");
        }
    }
}
