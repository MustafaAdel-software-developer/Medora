using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class ChangeOrderedByWithUserNameInOrders : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql
                (
                "UPDATE [Orders] SET [OrderedBy] = N'Emily Johnson'"
                );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}