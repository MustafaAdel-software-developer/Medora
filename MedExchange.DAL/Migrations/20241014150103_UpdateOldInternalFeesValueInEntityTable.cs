using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class UpdateOldInternalFeesValueInEntityTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE Entity SET InternalPracticeFees = 8");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            
        }
    }
}
