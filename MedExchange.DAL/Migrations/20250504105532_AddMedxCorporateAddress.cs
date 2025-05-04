namespace MedExchange.DAL.Migrations
{
    public partial class AddMedxCorporateAddress : Migration
    {
        private const string DefaultMedxCorporateLineOne = "P.O. Box 55294";
        private const string DefaultCity = "Little Rock";
        private const string DefaultState = "Arkansas";
        private const string DefaultZipCode = "72215";

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Add the new column without a default and allow NULLs temporarily
            migrationBuilder.AddColumn<Guid>(
                name: "MedxCorporateAddressId",
                table: "GlobalInfo",
                type: "uniqueidentifier",
                nullable: true); // note: nullable

            // 2. Insert the corporate address and update GlobalInfo
            migrationBuilder.Sql($@"
                DECLARE @MedxCorporateAddressId UNIQUEIDENTIFIER = NEWID();

                INSERT INTO Addresses (Id, LineOne, LineTwo, City, State, ZipCode, IsDeleted, CreatedAt, UpdatedAt)
                VALUES (@MedxCorporateAddressId, '{DefaultMedxCorporateLineOne}', NULL, '{DefaultCity}', '{DefaultState}', '{DefaultZipCode}', 0, GETUTCDATE(), GETUTCDATE());

                IF NOT EXISTS (SELECT 1 FROM GlobalInfo)
                BEGIN
                    INSERT INTO GlobalInfo (Id, PracticeNoticeEmail, PatientNoticeEmail, IsDeleted, IsEnabled, CreatedAt, MedxCorporateAddressId)
                    VALUES (NEWID(), 'practice@example.com', 'patient@example.com', 0, 0, GETUTCDATE(), @MedxCorporateAddressId);
                END
                ELSE
                BEGIN
                    UPDATE GlobalInfo
                    SET MedxCorporateAddressId = @MedxCorporateAddressId
                    WHERE MedxCorporateAddressId IS NULL;
                END
            ");

            // 3. Now enforce NOT NULL (only if all rows are set)
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT 1 FROM GlobalInfo WHERE MedxCorporateAddressId IS NULL)
                    THROW 50000, 'MedxCorporateAddressId is NULL for some rows in GlobalInfo.', 1;
            ");

            migrationBuilder.AlterColumn<Guid>(
                name: "MedxCorporateAddressId",
                table: "GlobalInfo",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            // 4. Add index and foreign key after valid data is in place
            migrationBuilder.CreateIndex(
                name: "IX_GlobalInfo_MedxCorporateAddressId",
                table: "GlobalInfo",
                column: "MedxCorporateAddressId");

            migrationBuilder.AddForeignKey(
                name: "FK_GlobalInfo_Addresses_MedxCorporateAddressId",
                table: "GlobalInfo",
                column: "MedxCorporateAddressId",
                principalTable: "Addresses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }


        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GlobalInfo_Addresses_MedxCorporateAddressId",
                table: "GlobalInfo");

            migrationBuilder.DropIndex(
                name: "IX_GlobalInfo_MedxCorporateAddressId",
                table: "GlobalInfo");

            migrationBuilder.DropColumn(
                name: "MedxCorporateAddressId",
                table: "GlobalInfo");
        }
    }
}
