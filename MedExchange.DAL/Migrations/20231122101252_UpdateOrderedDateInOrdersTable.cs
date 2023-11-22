using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class UpdateOrderedDateInOrdersTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql
    (
    "UPDATE [Orders]\r\nSET [OrderedDate] = '2023-10-30T17:04:23.8769837'\r\nWHERE [Id] IN (\r\n    '65606de4-4056-4dbd-ffc4-08dbd96a444d',\r\n    '54613f5f-9715-451d-ffc5-08dbd96a444d',\r\n    '52527211-1722-4a3a-ffc6-08dbd96a444d'\r\n);\r\n"
    );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}