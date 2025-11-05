using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class CreateSystemSupportedLanguagesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DocLanguageCustom",
                table: "OrderDocuments",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DocLanguageId",
                table: "OrderDocuments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DocLanguageCustom",
                table: "EntityDocuments",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DocLanguageId",
                table: "EntityDocuments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SystemSupportedLanguages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "getutcdate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemSupportedLanguages", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderDocuments_DocLanguageId",
                table: "OrderDocuments",
                column: "DocLanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityDocuments_DocLanguageId",
                table: "EntityDocuments",
                column: "DocLanguageId");

            migrationBuilder.AddForeignKey(
                name: "FK_EntityDocuments_SystemSupportedLanguages_DocLanguageId",
                table: "EntityDocuments",
                column: "DocLanguageId",
                principalTable: "SystemSupportedLanguages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderDocuments_SystemSupportedLanguages_DocLanguageId",
                table: "OrderDocuments",
                column: "DocLanguageId",
                principalTable: "SystemSupportedLanguages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.Sql(@"
                INSERT INTO SystemSupportedLanguages (Id, Name, IsEnabled, IsDeleted, CreatedAt)
                VALUES
                (NEWID(), 'Afrikaans', 1, 0, GETUTCDATE()),
                (NEWID(), 'Albanian', 1, 0, GETUTCDATE()),
                (NEWID(), 'Amharic', 1, 0, GETUTCDATE()),
                (NEWID(), 'Arabic', 1, 0, GETUTCDATE()),
                (NEWID(), 'Armenian (Eastern)', 1, 0, GETUTCDATE()),
                (NEWID(), 'Armenian (Western)', 1, 0, GETUTCDATE()),
                (NEWID(), 'Azerbaijani (Azeri)', 1, 0, GETUTCDATE()),
                (NEWID(), 'Bassa', 1, 0, GETUTCDATE()),
                (NEWID(), 'Belarusian', 1, 0, GETUTCDATE()),
                (NEWID(), 'Bengali', 1, 0, GETUTCDATE()),
                (NEWID(), 'Bosnian', 1, 0, GETUTCDATE()),
                (NEWID(), 'Braille', 1, 0, GETUTCDATE()),
                (NEWID(), 'Bulgarian', 1, 0, GETUTCDATE()),
                (NEWID(), 'Burmese', 1, 0, GETUTCDATE()),
                (NEWID(), 'Cambodian (Khmer)', 1, 0, GETUTCDATE()),
                (NEWID(), 'Cape Verde Creole', 1, 0, GETUTCDATE()),
                (NEWID(), 'Cebuano', 1, 0, GETUTCDATE()),
                (NEWID(), 'Chinese (Simplified)', 1, 0, GETUTCDATE()),
                (NEWID(), 'Chinese (Traditional)', 1, 0, GETUTCDATE()),
                (NEWID(), 'Chuukese', 1, 0, GETUTCDATE()),
                (NEWID(), 'Croatian', 1, 0, GETUTCDATE()),
                (NEWID(), 'Czech', 1, 0, GETUTCDATE()),
                (NEWID(), 'Danish', 1, 0, GETUTCDATE()),
                (NEWID(), 'Dari', 1, 0, GETUTCDATE()),
                (NEWID(), 'Dutch', 1, 0, GETUTCDATE()),
                (NEWID(), 'English', 1, 0, GETUTCDATE()),
                (NEWID(), 'Estonian', 1, 0, GETUTCDATE()),
                (NEWID(), 'Farsi (Persian)', 1, 0, GETUTCDATE()),
                (NEWID(), 'Finnish', 1, 0, GETUTCDATE()),
                (NEWID(), 'Flemmish', 1, 0, GETUTCDATE()),
                (NEWID(), 'French (Canada)', 1, 0, GETUTCDATE()),
                (NEWID(), 'French (France)', 1, 0, GETUTCDATE()),
                (NEWID(), 'Fulani', 1, 0, GETUTCDATE()),
                (NEWID(), 'Georgian', 1, 0, GETUTCDATE()),
                (NEWID(), 'German', 1, 0, GETUTCDATE()),
                (NEWID(), 'Greek', 1, 0, GETUTCDATE()),
                (NEWID(), 'Gujarati', 1, 0, GETUTCDATE()),
                (NEWID(), 'Haitian Creole', 1, 0, GETUTCDATE()),
                (NEWID(), 'Hakha Chin', 1, 0, GETUTCDATE()),
                (NEWID(), 'Hakka (Chinese)', 1, 0, GETUTCDATE()),
                (NEWID(), 'Hebrew', 1, 0, GETUTCDATE()),
                (NEWID(), 'Hindi', 1, 0, GETUTCDATE()),
                (NEWID(), 'Hmong', 1, 0, GETUTCDATE()),
                (NEWID(), 'Hungarian', 1, 0, GETUTCDATE()),
                (NEWID(), 'Icelandic', 1, 0, GETUTCDATE()),
                (NEWID(), 'Igbo/Ibo', 1, 0, GETUTCDATE()),
                (NEWID(), 'Ilocano', 1, 0, GETUTCDATE()),
                (NEWID(), 'Ilonggo (Hiligaynon)', 1, 0, GETUTCDATE()),
                (NEWID(), 'Indonesian', 1, 0, GETUTCDATE()),
                (NEWID(), 'Italian', 1, 0, GETUTCDATE()),
                (NEWID(), 'Japanese', 1, 0, GETUTCDATE()),
                (NEWID(), 'Javanese', 1, 0, GETUTCDATE()),
                (NEWID(), 'Kannada', 1, 0, GETUTCDATE()),
                (NEWID(), 'Karen', 1, 0, GETUTCDATE()),
                (NEWID(), 'Kazakh', 1, 0, GETUTCDATE()),
                (NEWID(), 'Kinyarwanda', 1, 0, GETUTCDATE()),
                (NEWID(), 'Kirundi', 1, 0, GETUTCDATE()),
                (NEWID(), 'Korean', 1, 0, GETUTCDATE()),
                (NEWID(), 'Kurdish (Kurmanji dialect)', 1, 0, GETUTCDATE()),
                (NEWID(), 'Kurdish (Sorani dialect)', 1, 0, GETUTCDATE()),
                (NEWID(), 'Kyrgyz/Kirgiz', 1, 0, GETUTCDATE()),
                (NEWID(), 'Lao (Laotian)', 1, 0, GETUTCDATE()),
                (NEWID(), 'Latvian', 1, 0, GETUTCDATE()),
                (NEWID(), 'Lithuanian', 1, 0, GETUTCDATE()),
                (NEWID(), 'Macedonian', 1, 0, GETUTCDATE()),
                (NEWID(), 'Malay (Malaysian)', 1, 0, GETUTCDATE()),
                (NEWID(), 'Mandinka', 1, 0, GETUTCDATE()),
                (NEWID(), 'Marathi', 1, 0, GETUTCDATE()),
                (NEWID(), 'Marshallese', 1, 0, GETUTCDATE()),
                (NEWID(), 'Mien', 1, 0, GETUTCDATE()),
                (NEWID(), 'Mongolian', 1, 0, GETUTCDATE()),
                (NEWID(), 'Montenegrin', 1, 0, GETUTCDATE()),
                (NEWID(), 'Navajo', 1, 0, GETUTCDATE()),
                (NEWID(), 'Nepali', 1, 0, GETUTCDATE()),
                (NEWID(), 'Norwegian', 1, 0, GETUTCDATE()),
                (NEWID(), 'Oromo', 1, 0, GETUTCDATE()),
                (NEWID(), 'Pashto', 1, 0, GETUTCDATE()),
                (NEWID(), 'Polish', 1, 0, GETUTCDATE()),
                (NEWID(), 'Portuguese (Brazil)', 1, 0, GETUTCDATE()),
                (NEWID(), 'Portuguese (Portugal)', 1, 0, GETUTCDATE()),
                (NEWID(), 'Punjabi', 1, 0, GETUTCDATE()),
                (NEWID(), 'Rohingya', 1, 0, GETUTCDATE()),
                (NEWID(), 'Romanian (Moldavan)', 1, 0, GETUTCDATE()),
                (NEWID(), 'Russian', 1, 0, GETUTCDATE()),
                (NEWID(), 'Serbian', 1, 0, GETUTCDATE()),
                (NEWID(), 'Slovak', 1, 0, GETUTCDATE()),
                (NEWID(), 'Slovenian', 1, 0, GETUTCDATE()),
                (NEWID(), 'Somali', 1, 0, GETUTCDATE()),
                (NEWID(), 'Spanish (Castilian)', 1, 0, GETUTCDATE()),
                (NEWID(), 'Spanish (Latin American)', 1, 0, GETUTCDATE()),
                (NEWID(), 'Spanish (other varieties)', 1, 0, GETUTCDATE()),
                (NEWID(), 'Swahili', 1, 0, GETUTCDATE()),
                (NEWID(), 'Swedish', 1, 0, GETUTCDATE()),
                (NEWID(), 'Tagalog', 1, 0, GETUTCDATE()),
                (NEWID(), 'Tamil', 1, 0, GETUTCDATE()),
                (NEWID(), 'Telugu', 1, 0, GETUTCDATE()),
                (NEWID(), 'Thai', 1, 0, GETUTCDATE()),
                (NEWID(), 'Tibetan', 1, 0, GETUTCDATE()),
                (NEWID(), 'Tigrinya', 1, 0, GETUTCDATE()),
                (NEWID(), 'Turkish', 1, 0, GETUTCDATE()),
                (NEWID(), 'Ukrainian', 1, 0, GETUTCDATE()),
                (NEWID(), 'Urdu', 1, 0, GETUTCDATE()),
                (NEWID(), 'Uzbek', 1, 0, GETUTCDATE()),
                (NEWID(), 'Vietnamese', 1, 0, GETUTCDATE()),
                (NEWID(), 'Wolof', 1, 0, GETUTCDATE()),
                (NEWID(), 'Yoruba', 1, 0, GETUTCDATE());
            ");

            migrationBuilder.Sql(@"
                DECLARE @EnglishId UNIQUEIDENTIFIER;

                SELECT @EnglishId = Id 
                FROM SystemSupportedLanguages 
                WHERE Name = 'English';

                IF @EnglishId IS NOT NULL
                BEGIN
                    UPDATE EntityDocuments
                    SET DocLanguageId = @EnglishId
                    WHERE DocLanguageId IS NULL;

                    UPDATE OrderDocuments
                    SET DocLanguageId = @EnglishId
                    WHERE DocLanguageId IS NULL;
                END
            ");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EntityDocuments_SystemSupportedLanguages_DocLanguageId",
                table: "EntityDocuments");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderDocuments_SystemSupportedLanguages_DocLanguageId",
                table: "OrderDocuments");

            migrationBuilder.DropIndex(
                name: "IX_OrderDocuments_DocLanguageId",
                table: "OrderDocuments");

            migrationBuilder.DropIndex(
                name: "IX_EntityDocuments_DocLanguageId",
                table: "EntityDocuments");

            migrationBuilder.DropColumn(
                name: "DocLanguageCustom",
                table: "OrderDocuments");

            migrationBuilder.DropColumn(
                name: "DocLanguageId",
                table: "OrderDocuments");

            migrationBuilder.DropColumn(
                name: "DocLanguageCustom",
                table: "EntityDocuments");

            migrationBuilder.DropColumn(
                name: "DocLanguageId",
                table: "EntityDocuments");

            migrationBuilder.DropTable(
                name: "SystemSupportedLanguages");
        }

    }
}
