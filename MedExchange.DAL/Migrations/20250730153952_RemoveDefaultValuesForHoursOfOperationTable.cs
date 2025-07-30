using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class RemoveDefaultValuesForHoursOfOperationTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DELETE FROM HoursOfOperation
                WHERE 
                    StartTime = '08:00:00'
                    AND EndTime = '17:00:00'
                    AND DayOfWork BETWEEN 2 AND 6
                    AND TimeType IN (1, 2)
                    AND IsDeleted = 0
                    AND CreatedAt = UpdatedAt
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
