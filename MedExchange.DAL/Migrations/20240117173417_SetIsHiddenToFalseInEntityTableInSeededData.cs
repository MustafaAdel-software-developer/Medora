using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class SetIsHiddenToFalseInEntityTableInSeededData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                UPDATE ENTITY 
                SET IsHidden = 0, IsEnabled = 1
            ");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
