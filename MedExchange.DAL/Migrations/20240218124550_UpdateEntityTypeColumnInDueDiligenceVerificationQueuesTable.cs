using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class UpdateEntityTypeColumnInDueDiligenceVerificationQueuesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
            UPDATE [DueDiligenceVerificationQueues] 
            SET [EntityType] = 2
            WHERE [Id] IN('ef499811-4855-42e9-f891-08dbd9652a77','648a8bf1-f060-4198-f892-08dbd9652a77')"
            );
            migrationBuilder.Sql(@"
            UPDATE [DueDiligenceVerificationQueues] 
            SET [EntityType] = 1
            WHERE [Id] IN('6f7e8d9c-1a2b-3c4d-5e6f-7a8b9c0d1e2f')"
           );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
