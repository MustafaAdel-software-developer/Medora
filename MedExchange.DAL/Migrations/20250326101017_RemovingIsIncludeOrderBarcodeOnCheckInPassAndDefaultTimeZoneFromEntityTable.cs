using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class RemovingIsIncludeOrderBarcodeOnCheckInPassAndDefaultTimeZoneFromEntityTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
            INSERT INTO [EntitySettings] (
                [Id],
                [Key],
                [Value],
                [EntityId],
                [CreatedAt],
                [UpdatedAt],
                [IsDeleted],
                [IsEnabled]
            )
            SELECT 
                NEWID(),
                'IsIncludeOrderBarcodeOnCheckInPass',
                CASE WHEN [IsIncludeOrderBarcodeOnCheckInPass] = 1 THEN 'true' ELSE 'false' END,
                [Id],
                GETUTCDATE(),
                GETUTCDATE(),
                0,
                1
            FROM 
                [Entity]
            WHERE 
                [IsIncludeOrderBarcodeOnCheckInPass] IS NOT NULL"
            );

            migrationBuilder.Sql(@"
            INSERT INTO [EntitySettings] (
                [Id],
                [Key],
                [Value],
                [EntityId],
                [CreatedAt],
                [UpdatedAt],
                [IsDeleted],
                [IsEnabled]
            )
            SELECT 
                NEWID(),
                'DefaultTimeZone',
                [DefaultTimeZone],
                [Id],
                GETUTCDATE(),
                GETUTCDATE(),
                0,
                1
            FROM 
                [Entity]
            WHERE 
                [DefaultTimeZone] IS NOT NULL
                AND [DefaultTimeZone] != ''"
        );

            migrationBuilder.DropColumn(
                name: "DefaultTimeZone",
                table: "Entity");

            migrationBuilder.DropColumn(
                name: "IsIncludeOrderBarcodeOnCheckInPass",
                table: "Entity");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DefaultTimeZone",
                table: "Entity",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsIncludeOrderBarcodeOnCheckInPass",
                table: "Entity",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
