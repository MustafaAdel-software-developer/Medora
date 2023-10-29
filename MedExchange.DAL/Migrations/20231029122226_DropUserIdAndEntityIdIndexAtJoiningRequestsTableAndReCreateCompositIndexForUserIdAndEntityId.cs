using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class DropUserIdAndEntityIdIndexAtJoiningRequestsTableAndReCreateCompositIndexForUserIdAndEntityId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
            name: "IX_JoiningRequests_ApplicationUserId",
            table: "JoiningRequests"
            );

            migrationBuilder.DropIndex(
                name: "IX_JoiningRequests_EntityId",
                table: "JoiningRequests"
            );

            migrationBuilder.CreateIndex(
            name: "IX_JoiningRequests_ApplicationUserId_EntityId",
            table: "JoiningRequests",
            columns: new[] { "ApplicationUserId", "EntityId" },
            unique: true
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_JoiningRequests_ApplicationUserId_EntityId",
                table: "JoiningRequests"
            );

            migrationBuilder.CreateIndex(
                name: "IX_JoiningRequests_ApplicationUserId",
                table: "JoiningRequests",
                column: "ApplicationUserId",
                unique: true,
                filter: "[ApplicationUserId] IS NOT NULL"
            );

            migrationBuilder.CreateIndex(
                name: "IX_JoiningRequests_EntityId",
                table: "JoiningRequests",
                column: "EntityId"
            );
        }
    }
}