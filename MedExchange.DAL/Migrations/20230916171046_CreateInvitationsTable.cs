using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class CreateInvitationsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EntityUsers_Entity_EntityId",
                table: "EntityUsers");

            migrationBuilder.DropIndex(
                name: "IX_EntityUsers_EntityId_ApplicationUserId",
                table: "EntityUsers");

            migrationBuilder.AlterColumn<Guid>(
                name: "EntityId",
                table: "EntityUsers",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.CreateTable(
                name: "Invitations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    JoiningDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InvitationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InvitedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeniedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invitations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Invitations_Entity_EntityId",
                        column: x => x.EntityId,
                        principalTable: "Entity",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_EntityUsers_EntityId_ApplicationUserId",
                table: "EntityUsers",
                columns: new[] { "EntityId", "ApplicationUserId" },
                unique: true,
                filter: "[EntityId] IS NOT NULL AND [ApplicationUserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Invitations_EntityId",
                table: "Invitations",
                column: "EntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_EntityUsers_Entity_EntityId",
                table: "EntityUsers",
                column: "EntityId",
                principalTable: "Entity",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EntityUsers_Entity_EntityId",
                table: "EntityUsers");

            migrationBuilder.DropTable(
                name: "Invitations");

            migrationBuilder.DropIndex(
                name: "IX_EntityUsers_EntityId_ApplicationUserId",
                table: "EntityUsers");

            migrationBuilder.AlterColumn<Guid>(
                name: "EntityId",
                table: "EntityUsers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EntityUsers_EntityId_ApplicationUserId",
                table: "EntityUsers",
                columns: new[] { "EntityId", "ApplicationUserId" },
                unique: true,
                filter: "[ApplicationUserId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_EntityUsers_Entity_EntityId",
                table: "EntityUsers",
                column: "EntityId",
                principalTable: "Entity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}