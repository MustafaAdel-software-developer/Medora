using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Hosting.Internal;
using Microsoft.Extensions.Hosting;
using System;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class UpdateSystemAdminUser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            if (ShouldApplyUpdate())
            {
                migrationBuilder.Sql(@"
UPDATE [identity].[Users]
SET [FirstName] = N'Simon',
    [LastName] = N'Dobretsov',
    [Email] = 'simon.dobretsov@acceleratedhcs.com',
    [UserName] = N'SimonDobretsov',
[NormalizedUserName] = N'SIMON DOBRETSOV',
[NormalizedEmail] = N'SIMON.DOBRETSOV@ACCELERATEDHCS.COM'
WHERE [Id] = N'66a7bbd9-eb5f-497b-bfa0-bd502380a5c8';

");
            }
            else
            {
                migrationBuilder.Sql(@"
UPDATE [identity].[Users]
SET [FirstName] = N'System',
    [LastName] = N'Admin',
    [Email] = 'systemadmin@example.com',
    [UserName] = N'SystemAdmin',
[NormalizedUserName] = N'SYSTEMADMIN',
[NormalizedEmail] = N'SYSTEMADMIN@EXAMPLE.COM'
WHERE [Id] = N'66a7bbd9-eb5f-497b-bfa0-bd502380a5c8';

");
            }
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            {
                migrationBuilder.Sql(@"
UPDATE [identity].[Users]
SET [FirstName] = N'System',
    [LastName] = N'Admin',
    [Email] = 'systemadmin@medx.com',
    [UserName] = N'SystemAdmin',
    [NormalizedUserName] = N'SYSTEMADMIN',
    [NormalizedEmail] = N'SYSTEMADMIN@MEDX.COM'
WHERE [Id] = N'66a7bbd9-eb5f-497b-bfa0-bd502380a5c8';
");
            }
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