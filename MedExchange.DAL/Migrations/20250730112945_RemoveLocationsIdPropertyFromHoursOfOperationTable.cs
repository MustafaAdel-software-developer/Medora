namespace MedExchange.DAL.Migrations
{
    public partial class RemoveLocationsIdPropertyFromHoursOfOperationTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HoursOfOperation_Locations_LocationsId",
                table: "HoursOfOperation");

            migrationBuilder.DropIndex(
                name: "IX_HoursOfOperation_LocationsId",
                table: "HoursOfOperation");

            migrationBuilder.DropColumn(
                name: "LocationsId",
                table: "HoursOfOperation");

            migrationBuilder.Sql(@"
                INSERT INTO HoursOfOperation (
                    Id,
                    DayOfWork,
                    TimeType,
                    StartTime,
                    EndTime,
                    LocationId,
                    CreatedAt,
                    UpdatedAt,
                    IsDeleted,
                    IsEnabled
                )
                SELECT
                    NEWID(),                 -- Id
                    days.DayOfWork,         -- DayOfWork: Mon�Fri (2�6)
                    types.TimeType,         -- TimeType: 1=Normal, 2=WalkIn
                    '08:00:00',             -- StartTime
                    '17:00:00',             -- EndTime
                    loc.Id,                 -- LocationId
                    GETUTCDATE(),           -- CreatedAt
                    GETUTCDATE(),           -- UpdatedAt
                    0,                      -- IsDeleted = false
                    1                       -- IsEnabled = true
                FROM
                    Locations loc
                CROSS JOIN (
                    SELECT 2 AS DayOfWork UNION ALL
                    SELECT 3 UNION ALL
                    SELECT 4 UNION ALL
                    SELECT 5 UNION ALL
                    SELECT 6
                ) AS days
                CROSS JOIN (
                    SELECT 1 AS TimeType UNION ALL
                    SELECT 2
                ) AS types
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM HoursOfOperation h
                    WHERE h.LocationId = loc.Id
                      AND h.DayOfWork = days.DayOfWork
                      AND h.TimeType = types.TimeType
                      AND h.IsDeleted = 0
                );
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "LocationsId",
                table: "HoursOfOperation",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HoursOfOperation_LocationsId",
                table: "HoursOfOperation",
                column: "LocationsId");

            migrationBuilder.AddForeignKey(
                name: "FK_HoursOfOperation_Locations_LocationsId",
                table: "HoursOfOperation",
                column: "LocationsId",
                principalTable: "Locations",
                principalColumn: "Id");

            migrationBuilder.Sql(@"
                DELETE FROM HoursOfOperation
                WHERE DayOfWork IN (2, 3, 4, 5, 6) -- Mon to Fri
                  AND TimeType IN (1, 2)           -- Normal & WalkIn
                  AND StartTime = '08:00:00'
                  AND EndTime = '17:00:00'
                  AND IsDeleted = 0;
            ");
        }
    }
}
