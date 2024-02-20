using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class ChangeIdentificationWithApplicationUserRelation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Identifications_Users_ApplicationUserId",
                table: "Identifications");

            migrationBuilder.AlterColumn<string>(
                name: "ApplicationUserId",
                table: "Identifications",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Identifications_ApplicationUserId",
                table: "Identifications",
                column: "ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Identifications_Users_ApplicationUserId",
                table: "Identifications",
                column: "ApplicationUserId",
                principalSchema: "identity",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Identifications_Users_ApplicationUserId",
                table: "Identifications");

            migrationBuilder.DropIndex(
                name: "IX_Identifications_ApplicationUserId",
                table: "Identifications");

            migrationBuilder.AlterColumn<string>(
                name: "ApplicationUserId",
                table: "Identifications",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");


            migrationBuilder.AddForeignKey(
                name: "FK_Identifications_Users_ApplicationUserId",
                table: "Identifications",
                column: "ApplicationUserId",
                principalSchema: "identity",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
