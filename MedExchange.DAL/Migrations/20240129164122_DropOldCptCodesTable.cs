using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class DropOldCptCodesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BillableItems_CptCodes_CptCodeId",
                table: "BillableItems");

            migrationBuilder.DropTable(
                name: "CptCodes");

            migrationBuilder.DropIndex(
                name: "IX_BillableItems_CptCodeId",
                table: "BillableItems");

            migrationBuilder.DropColumn(
                name: "CptCodeId",
                table: "BillableItems");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CptCodeId",
                table: "BillableItems",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "CptCodes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    Carrier = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FacilityPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Hcpcs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Locality = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Mod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Non_FacilityPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Procstat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CptCodes", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BillableItems_CptCodeId",
                table: "BillableItems",
                column: "CptCodeId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_BillableItems_CptCodes_CptCodeId",
                table: "BillableItems",
                column: "CptCodeId",
                principalTable: "CptCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
