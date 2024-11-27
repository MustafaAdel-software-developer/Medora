using System;
using MedExchange.Common.Concretes.Services.GenericService;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class AddRegisterationCodeTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            if (!ShouldApplyUpdate())
            {
                migrationBuilder.CreateTable(
                    name: "RegisterationCode",
                    columns: table => new
                    {
                        Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                        Code = table.Column<string>(type: "nvarchar(450)", nullable: false),
                        IsUsed = table.Column<bool>(type: "bit", nullable: false),
                        UsedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                        UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                        CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                        UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                        DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                        IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                        IsEnabled = table.Column<bool>(type: "bit", nullable: false)
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_RegisterationCode", x => x.Id);
                        table.ForeignKey(
                            name: "FK_RegisterationCode_Users_UserId",
                            column: x => x.UserId,
                            principalSchema: "identity",
                            principalTable: "Users",
                            principalColumn: "Id");
                    });

                migrationBuilder.CreateIndex(
                    name: "IX_RegisterationCode_Code",
                    table: "RegisterationCode",
                    column: "Code",
                    unique: true);

                migrationBuilder.CreateIndex(
                    name: "IX_RegisterationCode_UserId",
                    table: "RegisterationCode",
                    column: "UserId",
                    unique: true,
                    filter: "[UserId] IS NOT NULL");
            }
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            
            migrationBuilder.DropTable(
                name: "RegisterationCode");
        }

        private bool ShouldApplyUpdate()
        {
            var config = GetConfiguration();
            return config.GetValue<bool>("MigrationSettings:ApplyUpdateSystemAdminUser");
        }

        private IConfigurationRoot GetConfiguration()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            return builder.Build();
        }
    }
}