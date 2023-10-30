using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class DataSeeding : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
GO
INSERT INTO [identity].[Users]
    ([Id], [FirstName], [MiddleName], [LastName], [Suffix], [DateOfBirth], [Gender], [IsAdmin], [IsDeleted], [CreatedAt], [UpdatedAt], [DeletedAt], [LastLogOut], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed], [PasswordHash], [SecurityStamp], [ConcurrencyStamp], [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled], [AccessFailedCount], [IsEnabled])
VALUES
    (N'77e7bbd9-eb5f-497b-bfa0-bd502380a5c8', N'Emily', N'Anne', N'Johnson', N'Jr.', CAST(N'1990-06-15T00:00:00.0000000' AS DateTime2), 2, 0, 0, CAST(N'2023-10-30T17:01:41.8318177' AS DateTime2), NULL, NULL, NULL, N'EmilyJohnson132958', N'EMILYJOHNSON132958', N'emilyjohnson@example.com', N'EMILYJOHNSON@EXAMPLE.COM', 1, N'AQAAAAEAACcQAAAAEOb6Bb4PHBojFD0k+GLywp42678Ti6dwX6Zfj0w3C1BEPBd+V0QE/baDlrCZECDoKQ==', N'2LJOHZHSFANBBIRVDR6ZVHFXRSCMASA3', N'd7978d21-096b-48eb-a45c-cf1d1b35a852', N'123-456-7890', 0, 0, NULL, 1, 0, 0),
    (N'828424f7-62e5-4329-bede-b694d48151d7', N'John', N'Robert', N'Doe', N'Jr.', CAST(N'1985-05-15T00:00:00.0000000' AS DateTime2), 1, 0, 0, CAST(N'2023-10-30T14:51:07.5267698' AS DateTime2), NULL, NULL, NULL, N'JohnDoe628763', N'JOHNDOE628763', N'johndoe@example.com', N'JOHNDOE@EXAMPLE.COM', 1, N'AQAAAAEAACcQAAAAEE5MuRArvwGIDdz2U/wyA+nL+DHqZbLL9ADpUzvCUsfx5lnpggA5njRDJuU/ZW/mWg==', N'IQFBVLQHAEWRS4ZDB5BA4JX2QTRPAXA6', N'cbe7580c-0176-40ff-aabb-7ab65e63b91d', N'123-456-7890', 0, 0, NULL, 1, 0, 0),
    (N'936da19b-a839-4a3a-ad58-730025a0bc38', N'John', N'Michael', N'Smith', N'Sr.', CAST(N'1985-10-20T00:00:00.0000000' AS DateTime2), 1, 0, 0, CAST(N'2023-10-30T17:46:23.2594872' AS DateTime2), NULL, NULL, NULL, N'JohnSmith474557', N'JOHNSMITH474557', N'johnsmith@example.com', N'JOHNSMITH@EXAMPLE.COM', 1, N'AQAAAAEAACcQAAAAEJlR2VhHRTDVCPtzuWJIuS1oHTp6t+Qvn757HqoWPgdpzcjylJ9vKaF3rrQQcG491Q==', N'ET3UKPWUIILRD4KFPYTRAWLJESORQDHO', N'cfb97492-9989-443d-884f-6bc30245d227', N'555-123-4567', 0, 0, NULL, 1, 0, 0);
GO
INSERT INTO [FileDetails]
    ([Id], [FilePath], [FileType], [Name], [CreatedAt], [UpdatedAt], [DeletedAt], [IsDeleted], [FilePropertyName], [IsEnabled])
VALUES
    (N'd3c521c7-fcf4-4eb5-ef53-08dbd9593d88', N'Resources\ABC20231030150422781.jpg', 2, N'ABC.jpg', CAST(N'2023-10-30T15:04:22.7823551' AS DateTime2), NULL, NULL, 0, 3, 0),
    (N'533025ac-b32a-42dc-ef54-08dbd9593d88', N'Resources\XYZ20231030150723004.jpeg', 3, N'XYZ.jpeg', CAST(N'2023-10-30T15:07:23.0061319' AS DateTime2), NULL, NULL, 0, 3, 0),
    (N'3be70d7b-f0a3-43fc-28bf-08dbd96e7f68', N'Resources\EmilySelfie20231030173441004.jpg', 2, N'EmilySelfie.jpg', CAST(N'2023-10-30T17:34:41.0205578' AS DateTime2), NULL, NULL, 0, 4, 0),
    (N'f7d0b79e-0a9c-4748-28c0-08dbd96e7f68', N'Resources\EmilyDriverLicense20231030173611808.jpg', 2, N'EmilyDriverLicense.jpg', CAST(N'2023-10-30T17:36:11.8121544' AS DateTime2), NULL, NULL, 0, 1, 0);
GO
INSERT INTO [Addresses]
    ([Id], [LineOne], [LineTwo], [State], [City], [ZipCode], [CreatedAt], [UpdatedAt], [DeletedAt], [IsDeleted], [IsEnabled])
VALUES
    (N'59dfa8e6-84c0-4efe-7ee5-08dbd9599862', N'789 Elm Street', N'Suite 200', N'New York', N'New York City', N'10001', CAST(N'2023-10-30T15:05:03.4957972' AS DateTime2), NULL, NULL, 0, 0),
    (N'deb5f778-760f-4e54-7ee6-08dbd9599862', N'456 Pine Avenue', N'Floor 5', N'New York', N'Albany', N'12207', CAST(N'2023-10-30T15:05:03.5382987' AS DateTime2), NULL, NULL, 0, 0),
    (N'31b73892-48e6-4674-46b1-08dbd95c071e', N'123 Maple Avenue', N'Suite 300', N'California', N'San Diego', N'92101', CAST(N'2023-10-30T15:22:28.2690016' AS DateTime2), NULL, NULL, 0, 0),
    (N'0f8590cd-ffca-4d25-1604-08dbd96ef20f', N'789 Oak Street', N'Suite 500', N'California', N'San Diego', N'92101', CAST(N'2023-10-30T17:43:35.7955490' AS DateTime2), NULL, NULL, 0, 0);
GO
INSERT INTO [Entity]
    ([Id], [DoingBusinessAsName], [IsApproved], [EntityType], [Name], [CreatedAt], [UpdatedAt], [DeletedAt], [IsDeleted], [EntityPrincipalAddressId], [IsEnabled], [IsRenderingEnabled], [RegisteredAgentAddressId], [TechnicalSupportEmail], [TechnicalSupportName], [TechnicalSupportPhoneNumber], [Description], [EntityImage])
VALUES
    (N'e4aef9b7-0aea-4017-15dc-08dbd959986b', N'ABC Clinic', 0, 1, N'ABC Medical Center', CAST(N'2023-10-30T15:05:03.5517060' AS DateTime2), CAST(N'2023-10-30T15:26:55.3224336' AS DateTime2), NULL, 0, N'59dfa8e6-84c0-4efe-7ee5-08dbd9599862', 1, 1, N'deb5f778-760f-4e54-7ee6-08dbd9599862', N'support@abcclinic.com', N'Dr. Sarah Johnson', N'123-456-7890', NULL, N'd3c521c7-fcf4-4eb5-ef53-08dbd9593d88'),
    (N'054e7434-255d-47c6-5bb3-08dbd95c0724', N'XYZ Medical Group', 0, 2, N'John Doe', CAST(N'2023-10-30T15:22:28.3090605' AS DateTime2), CAST(N'2023-10-30T16:27:53.2046499' AS DateTime2), NULL, 0, N'31b73892-48e6-4674-46b1-08dbd95c071e', 1, 1, NULL, NULL, NULL, NULL, NULL, N'533025ac-b32a-42dc-ef54-08dbd9593d88'),
    (N'537dae77-d4cb-444c-a574-08dbd96ef218', N'Sunrise Inc.', 0, 2, N'Sunrise Enterprises', CAST(N'2023-10-30T17:43:35.8093713' AS DateTime2), CAST(N'2023-10-30T17:44:42.8868625' AS DateTime2), NULL, 0, N'0f8590cd-ffca-4d25-1604-08dbd96ef20f', 1, 1, NULL, NULL, NULL, NULL, NULL, N'3be70d7b-f0a3-43fc-28bf-08dbd96e7f68');
GO
INSERT INTO [identity].[UserRoles]
    ([UserId], [RoleId], [CreatedAt], [DeletedAt], [EntityId], [IsDeleted], [IsEnabled], [UpdatedAt])
VALUES
    (N'77e7bbd9-eb5f-497b-bfa0-bd502380a5c8', N'81102d2f-386e-4597-bdcd-d34915348b18', CAST(N'2023-10-30T17:43:35.8093713' AS DateTime2), NULL, N'537dae77-d4cb-444c-a574-08dbd96ef218', 0, 1, NULL),
    (N'828424f7-62e5-4329-bede-b694d48151d7', N'81102d2f-386e-4597-bdcd-d34915348b18', CAST(N'2023-10-30T15:05:03.5517060' AS DateTime2), NULL, N'e4aef9b7-0aea-4017-15dc-08dbd959986b', 0, 1, NULL),
    (N'828424f7-62e5-4329-bede-b694d48151d7', N'81102d2f-386e-4597-bdcd-d34915348b18', CAST(N'2023-10-30T15:22:28.3090605' AS DateTime2), NULL, N'054e7434-255d-47c6-5bb3-08dbd95c0724', 0, 1, NULL);
GO
INSERT INTO [EntityUsers]
    ([Id], [IsOwner], [IsApproved], [EntityId], [ApplicationUserId], [CreatedAt], [UpdatedAt], [DeletedAt], [IsDeleted], [IsCertified], [IsEnabled], [LastCertifiedDate])
VALUES
    (N'b1767d14-744d-4001-8674-08dbd9599899', 1, 1, N'e4aef9b7-0aea-4017-15dc-08dbd959986b', N'828424f7-62e5-4329-bede-b694d48151d7', CAST(N'2023-10-30T15:05:03.8553462' AS DateTime2), NULL, NULL, 0, 1, 1, NULL),
    (N'0fbbdc16-b247-44d0-c050-08dbd95c0751', 1, 1, N'054e7434-255d-47c6-5bb3-08dbd95c0724', N'828424f7-62e5-4329-bede-b694d48151d7', CAST(N'2023-10-30T15:22:28.6020796' AS DateTime2), NULL, NULL, 0, 1, 1, NULL),
    (N'5f568270-6273-4850-5051-08dbd96ef229', 1, 1, N'537dae77-d4cb-444c-a574-08dbd96ef218', N'77e7bbd9-eb5f-497b-bfa0-bd502380a5c8', CAST(N'2023-10-30T17:43:35.8502514' AS DateTime2), CAST(N'2023-10-30T17:44:42.9302858' AS DateTime2), NULL, 0, 1, 1, NULL);
GO
INSERT INTO [Locations]
    ([Id], [AddressId], [IsEnabled], [EntityId], [CreatedAt], [UpdatedAt], [DeletedAt], [IsDeleted], [Name])
VALUES
    (N'6144a07d-b824-463a-e6e8-08dbd9599885', N'59dfa8e6-84c0-4efe-7ee5-08dbd9599862', 1, N'e4aef9b7-0aea-4017-15dc-08dbd959986b', CAST(N'2023-10-30T15:05:03.7273793' AS DateTime2), NULL, NULL, 0, N'Entity Principal Address'),
    (N'dcc79ce2-223d-472d-d89c-08dbd95c073c', N'31b73892-48e6-4674-46b1-08dbd95c071e', 1, N'054e7434-255d-47c6-5bb3-08dbd95c0724', CAST(N'2023-10-30T15:22:28.4693203' AS DateTime2), NULL, NULL, 0, N'Entity Principal Address'),
    (N'4a8e0bd5-055c-4faa-06df-08dbd96ef21d', N'0f8590cd-ffca-4d25-1604-08dbd96ef20f', 1, N'537dae77-d4cb-444c-a574-08dbd96ef218', CAST(N'2023-10-30T17:43:35.8254261' AS DateTime2), NULL, NULL, 0, N'Entity Principal Address');
GO

INSERT INTO [Identifications]
    ([Id], [ModelType], [ModelId], [TaxID], [ApplicationUserId], [EntityId], [CreatedAt], [UpdatedAt], [DeletedAt], [IsDeleted], [IdentityImageId], [SelfieImageId], [IsEnabled])
VALUES
    (N'186e7f15-2341-4257-7398-08dbd95998a6', 1, N'e4aef9b7-0aea-4017-15dc-08dbd959986b', N'98-7654321', N'828424f7-62e5-4329-bede-b694d48151d7', N'e4aef9b7-0aea-4017-15dc-08dbd959986b', CAST(N'2023-10-30T15:05:03.9402812' AS DateTime2), NULL, NULL, 0, N'00000000-0000-0000-0000-000000000000', N'00000000-0000-0000-0000-000000000000', 0),
    (N'2a5684ec-5dca-4e28-1889-08dbd95c075f', 2, N'828424f7-62e5-4329-bede-b694d48151d7', N'112-23-3445', N'828424f7-62e5-4329-bede-b694d48151d7', N'054e7434-255d-47c6-5bb3-08dbd95c0724', CAST(N'2023-10-30T15:22:28.6925503' AS DateTime2), NULL, NULL, 0, N'fc96ef49-b2d5-4573-37cf-08dbd95bd385', N'62316c66-8944-4bac-37ce-08dbd95bd385', 0),
    (N'7dac3447-7f27-483d-858a-08dbd96ef232', 2, N'77e7bbd9-eb5f-497b-bfa0-bd502380a5c8', N'987-65-4321', N'77e7bbd9-eb5f-497b-bfa0-bd502380a5c8', N'537dae77-d4cb-444c-a574-08dbd96ef218', CAST(N'2023-10-30T17:43:35.8716537' AS DateTime2), NULL, NULL, 0, N'f7d0b79e-0a9c-4748-28c0-08dbd96e7f68', N'3be70d7b-f0a3-43fc-28bf-08dbd96e7f68', 0);
GO
INSERT INTO [AssignTaxonomies]
    ([Id], [CreatedAt], [UpdatedAt], [DeletedAt], [IsDeleted], [IdentifierId], [IsPrimary], [TaxonomyId], [IsEnabled])
VALUES
    (N'fe72e115-7d18-49bc-8402-08dbd95ca615', CAST(N'2023-10-30T15:26:54.9647669' AS DateTime2), NULL, NULL, 0, N'186e7f15-2341-4257-7398-08dbd95998a6', 1, 40, 0),
    (N'59f5296e-0814-4880-8403-08dbd95ca615', CAST(N'2023-10-30T15:26:55.0566790' AS DateTime2), NULL, NULL, 0, N'186e7f15-2341-4257-7398-08dbd95998a6', 0, 60, 0),
    (N'487c6b7f-c74a-4829-62ee-08dbd9652a08', CAST(N'2023-10-30T16:27:52.2562741' AS DateTime2), NULL, NULL, 0, N'2a5684ec-5dca-4e28-1889-08dbd95c075f', 1, 99, 0),
    (N'5a57c96e-576a-42c6-62ef-08dbd9652a08', CAST(N'2023-10-30T17:44:42.7232120' AS DateTime2), NULL, NULL, 0, N'7dac3447-7f27-483d-858a-08dbd96ef232', 1, 79, 0),
    (N'cf16be10-2ea3-4e60-62f0-08dbd9652a08', CAST(N'2023-10-30T17:44:42.7517071' AS DateTime2), NULL, NULL, 0, N'7dac3447-7f27-483d-858a-08dbd96ef232', 0, 70, 0);
GO
INSERT INTO [MedicalLicenses]
    ([Id], [LicenseNumber], [CreatedAt], [UpdatedAt], [DeletedAt], [IsDeleted], [IdentifierId], [StateId], [IsEnabled])
VALUES
    (N'8112baf4-cb89-40a7-91d2-08dbd9652a57', N'AB1234567890', CAST(N'2023-10-30T16:27:52.8338085' AS DateTime2), NULL, NULL, 0, N'2a5684ec-5dca-4e28-1889-08dbd95c075f', N'c33f5e7d-9f38-4e95-8f7e-d5c63199c8b9', 0),
    (N'ea724106-c6f2-47d7-91d3-08dbd9652a57', N'AB1234567890', CAST(N'2023-10-30T17:44:42.7845667' AS DateTime2), NULL, NULL, 0, N'7dac3447-7f27-483d-858a-08dbd96ef232', N'727d5ab6-1213-41d2-8d10-6d524b0d4a49', 0);
GO
INSERT INTO [NPIs]
    ([Id], [NpiNumber], [CreatedAt], [UpdatedAt], [DeletedAt], [IsDeleted], [IdentifierId], [IsEnabled])
VALUES
    (N'9b7a5b79-a6c6-4a74-fc7c-08dbd95ca626', N'1234567890', CAST(N'2023-10-30T15:26:55.0832964' AS DateTime2), NULL, NULL, 0, N'186e7f15-2341-4257-7398-08dbd95998a6', 0),
    (N'59eeed8d-46af-4cb9-fc7d-08dbd95ca626', N'0987654321', CAST(N'2023-10-30T15:26:55.1216488' AS DateTime2), NULL, NULL, 0, N'186e7f15-2341-4257-7398-08dbd95998a6', 0),
    (N'00d8e94a-6cad-41a1-1219-08dbd9652a4e', N'6843795143', CAST(N'2023-10-30T16:27:52.7724095' AS DateTime2), NULL, NULL, 0, N'2a5684ec-5dca-4e28-1889-08dbd95c075f', 0),
    (N'73e2e10d-0a20-4f1c-121a-08dbd9652a4e', N'6843795143', CAST(N'2023-10-30T17:44:42.7703647' AS DateTime2), NULL, NULL, 0, N'7dac3447-7f27-483d-858a-08dbd96ef232', 0);
GO

INSERT INTO [DueDiligenceVerificationQueues]
    ([Id], [Status], [ApprovedAt], [ApprovedBy], [DeniedAt], [DeniedBy], [IdentificationId], [CreatedAt], [UpdatedAt], [DeletedAt], [IsDeleted], [IsEnabled])
VALUES
    (N'ef499811-4855-42e9-f891-08dbd9652a77', 1, NULL, NULL, NULL, NULL, N'2a5684ec-5dca-4e28-1889-08dbd95c075f', CAST(N'2023-10-30T16:27:53.0484726' AS DateTime2), NULL, NULL, 0, 0),
    (N'648a8bf1-f060-4198-f892-08dbd9652a77', 1, NULL, NULL, NULL, NULL, N'7dac3447-7f27-483d-858a-08dbd96ef232', CAST(N'2023-10-30T17:44:42.8470547' AS DateTime2), NULL, NULL, 0, 0),
    (N'6f7e8d9c-1a2b-3c4d-5e6f-7a8b9c0d1e2f', 1, NULL, NULL, NULL, NULL, N'186e7f15-2341-4257-7398-08dbd95998a6', CAST(N'2023-10-30T15:05:03.9402812' AS DateTime2), NULL, NULL, 0, 0);
GO
INSERT INTO [Services]
    ([Id], [Description], [MinFees], [MaxFees], [IsTemplate], [RequiredDocsId], [EntityId], [Name], [CreatedAt], [UpdatedAt], [DeletedAt], [IsDeleted], [IsEnabled], [CptCodeId])
VALUES
    (N'059f2dbd-d7be-4e53-ce9e-08dbd965eaa7', N'The MAGNETOM Skyra is a state-of-the-art MRI system known for its high image quality, patient comfort, and streamlined workflow. With advanced technology and user-friendly features, it enables precise and reliable diagnostic imaging for various medical applications, including soft tissue evaluation, neurological studies, musculoskeletal assessments, and cardiovascular examinations.', NULL, NULL, 0, NULL, N'e4aef9b7-0aea-4017-15dc-08dbd959986b', N'MAGNETOM Skyra', CAST(N'2023-10-30T16:33:15.4818118' AS DateTime2), NULL, NULL, 0, 0, N'1a4d6e3f-8c09-2b1d-e571-cc40b95b7123'),
    (N'4eda22f3-2ee6-4478-ce9f-08dbd965eaa7', N'The Signa Voyager is an advanced MRI system known for its high-quality imaging and patient-friendly design. With its precise diagnostic capabilities, it is widely used for various medical assessments, including neurology, orthopedics, cardiology, and oncology. The system''s user-friendly interface and efficient workflow contribute to a seamless experience for both patients and medical professionals, making it a valuable tool in modern healthcare facilities.', NULL, NULL, 0, NULL, N'054e7434-255d-47c6-5bb3-08dbd95c0724', N'Signa Voyagers', CAST(N'2023-10-30T17:11:22.4113530' AS DateTime2), NULL, NULL, 0, 0, N'2b5e7f4a-2d5d-3c2d-b93f-76a899b144d1');
GO
INSERT INTO [Orders]
    ([Id], [Status], [OrderedBy], [CancelledBy], [OrderedDate], [ScheduledDate], [PatientInfoId], [ServiceId], [CreatedAt], [UpdatedAt], [DeletedAt], [IsDeleted], [IsEnabled], [ArchievedAt], [ArchievedBy], [Charge])
VALUES
    (N'65606de4-4056-4dbd-ffc4-08dbd96a444d', 3, N'77e7bbd9-eb5f-497b-bfa0-bd502380a5c8', NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, N'3fa85f64-5717-4562-b3fc-2c963f66afa6', N'059f2dbd-d7be-4e53-ce9e-08dbd965eaa7', CAST(N'2023-10-30T17:04:23.8769837' AS DateTime2), NULL, NULL, 0, 1, NULL, NULL, CAST(94.00 AS Decimal(18, 2))),
    (N'54613f5f-9715-451d-ffc5-08dbd96a444d', 3, N'77e7bbd9-eb5f-497b-bfa0-bd502380a5c8', NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, N'3fa85f64-5717-4562-b3fc-2c963f66afa6', N'059f2dbd-d7be-4e53-ce9e-08dbd965eaa7', CAST(N'2023-10-30T17:08:37.2902999' AS DateTime2), NULL, NULL, 0, 1, NULL, NULL, CAST(94.00 AS Decimal(18, 2))),
    (N'52527211-1722-4a3a-ffc6-08dbd96a444d', 3, N'77e7bbd9-eb5f-497b-bfa0-bd502380a5c8', NULL, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), NULL, N'3fa85f64-5717-4562-b3fc-2c963f66afa6', N'4eda22f3-2ee6-4478-ce9f-08dbd965eaa7', CAST(N'2023-10-30T17:12:25.6727667' AS DateTime2), NULL, NULL, 0, 1, NULL, NULL, CAST(199.00 AS Decimal(18, 2)));

");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}