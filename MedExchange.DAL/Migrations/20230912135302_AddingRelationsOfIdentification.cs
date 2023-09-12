using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddingRelationsOfIdentification : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "Identification",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EntityId",
                table: "Identification",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "DueDiligenceVerificationQueues",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ApprovedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeniedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeniedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdentificationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DueDiligenceVerificationQueues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DueDiligenceVerificationQueues_Identification_IdentificationId",
                        column: x => x.IdentificationId,
                        principalTable: "Identification",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Identification_ApplicationUserId",
                table: "Identification",
                column: "ApplicationUserId",
                unique: true,
                filter: "[ApplicationUserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Identification_EntityId",
                table: "Identification",
                column: "EntityId");

            migrationBuilder.CreateIndex(
                name: "IX_DueDiligenceVerificationQueues_IdentificationId",
                table: "DueDiligenceVerificationQueues",
                column: "IdentificationId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Identification_Entity_EntityId",
                table: "Identification",
                column: "EntityId",
                principalTable: "Entity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Identification_Users_ApplicationUserId",
                table: "Identification",
                column: "ApplicationUserId",
                principalSchema: "identity",
                principalTable: "Users",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Identification_Entity_EntityId",
                table: "Identification");

            migrationBuilder.DropForeignKey(
                name: "FK_Identification_Users_ApplicationUserId",
                table: "Identification");

            migrationBuilder.DropTable(
                name: "DueDiligenceVerificationQueues");

            migrationBuilder.DropIndex(
                name: "IX_Identification_ApplicationUserId",
                table: "Identification");

            migrationBuilder.DropIndex(
                name: "IX_Identification_EntityId",
                table: "Identification");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "Identification");

            migrationBuilder.DropColumn(
                name: "EntityId",
                table: "Identification");
        }
    }
}