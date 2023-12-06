using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddLastCertifiedDateInEntityUsersData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                @"
        UPDATE [EntityUsers]
        SET [LastCertifiedDate] =
            CASE
                WHEN Id = 'b1767d14-744d-4001-8674-08dbd9599899' THEN N'2023-10-30T15:05:03.8553462'
                WHEN Id = '0fbbdc16-b247-44d0-c050-08dbd95c0751' THEN N'2023-10-30T15:22:28.6020796'
                WHEN Id = '5f568270-6273-4850-5051-08dbd96ef229' THEN N'2023-10-30T17:43:35.8502514'
            END;
        "
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}