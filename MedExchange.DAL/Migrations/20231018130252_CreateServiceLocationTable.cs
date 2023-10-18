using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class CreateServiceLocationTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServiceLocations_Locations_LocationsId",
                table: "ServiceLocations");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceLocations_Services_ServicesId",
                table: "ServiceLocations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ServiceLocations",
                table: "ServiceLocations");

            migrationBuilder.DropIndex(
                name: "IX_ServiceLocations_ServicesId",
                table: "ServiceLocations");

            migrationBuilder.RenameColumn(
                name: "ServicesId",
                table: "ServiceLocations",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "LocationsId",
                table: "ServiceLocations",
                newName: "LocationId");

            migrationBuilder.AddColumn<Guid>(
                name: "ServiceId",
                table: "ServiceLocations",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "ServiceLocations",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "ServiceLocations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ServiceLocations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEnabled",
                table: "ServiceLocations",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "ServiceLocations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsEnabled",
                table: "Orders",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ServiceLocations",
                table: "ServiceLocations",
                columns: new[] { "ServiceId", "LocationId" });

            migrationBuilder.CreateIndex(
                name: "IX_ServiceLocations_LocationId",
                table: "ServiceLocations",
                column: "LocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceLocations_Locations_LocationId",
                table: "ServiceLocations",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceLocations_Services_ServiceId",
                table: "ServiceLocations",
                column: "ServiceId",
                principalTable: "Services",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServiceLocations_Locations_LocationId",
                table: "ServiceLocations");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceLocations_Services_ServiceId",
                table: "ServiceLocations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ServiceLocations",
                table: "ServiceLocations");

            migrationBuilder.DropIndex(
                name: "IX_ServiceLocations_LocationId",
                table: "ServiceLocations");

            migrationBuilder.DropColumn(
                name: "ServiceId",
                table: "ServiceLocations");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "ServiceLocations");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "ServiceLocations");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ServiceLocations");

            migrationBuilder.DropColumn(
                name: "IsEnabled",
                table: "ServiceLocations");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "ServiceLocations");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "ServiceLocations",
                newName: "ServicesId");

            migrationBuilder.RenameColumn(
                name: "LocationId",
                table: "ServiceLocations",
                newName: "LocationsId");

            migrationBuilder.AlterColumn<bool>(
                name: "IsEnabled",
                table: "Orders",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ServiceLocations",
                table: "ServiceLocations",
                columns: new[] { "LocationsId", "ServicesId" });

            migrationBuilder.CreateIndex(
                name: "IX_ServiceLocations_ServicesId",
                table: "ServiceLocations",
                column: "ServicesId");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceLocations_Locations_LocationsId",
                table: "ServiceLocations",
                column: "LocationsId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceLocations_Services_ServicesId",
                table: "ServiceLocations",
                column: "ServicesId",
                principalTable: "Services",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}