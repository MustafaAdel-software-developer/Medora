using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedExchange.DAL.Migrations
{
    public partial class SeedingExtraCPTCodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                              INSERT [CptCodes] ([CPTCode], [CriticalMod], [Description], [FriendlyFull], [FriendlyShort]) VALUES
                                (N'71047', NULL, N'Radiologic examination, chest; 3 views',N'X-ray showing 3 views of the chest',N'Chest X-ray'),
                                (N'73070', NULL, N'Radiologic examination, elbow; complete, 2 views',N'X-rays showing 2 views of the elbow joint',N'X-ray of elbow'),
                                (N'73050', NULL, N'Radiologic examination of the acromioclavicular (AC) joints of both shoulders',N'X-Ray examination of the acromioclavicular (AC) joints of both shoulders',N'X-Ray AC Joints'),
                                (N'73650', NULL, N'Radiological examination of the calcaneus (heel bone), requiring a minimum of two X-ray views',N'Radiological examination of the calcaneus (heel bone), requiring a minimum of two X-ray views',N'X-ray of the heel bone (calcaneus)'),
                                (N'72052', NULL, N'Radiologic examination, spine, cervical; 6+ views',N'X-ray showing at least 6 views of the back of neck (cervical spine)',N'X-ray of upper spine (neck)'),
                                (N'70150', NULL, N'Radiologic examination of the facial bones',N'X-ray showing the facial bones',N'X-ray of the facial bones'),
                                (N'73523', NULL, N'Radiologic examination, hips, bilateral, with pelvis when performed; 5 views',N'X-ray showing multiple views of both hips, along with the pelvis.',N'X-ray of hips and pelvis'),
                                (N'71110', NULL, N'Radiologic examination, ribs, bilateral; 3 views',N'X-ray showing 3 views of the ribs',N'X-ray of ribs'),
                                (N'73010', NULL, N'Radiologic examination of the scapula, complete',N'X-ray of the scapula, complete',N'X-ray of the shoulder blade'),
                                (N'70360', NULL, N'Radiologic examination, cervical spine and surrounding soft tissues',N'X-ray of the cervical spine and surrounding soft tissues',N'X-ray of the neck and soft tissues'),
                                (N'71130', NULL, N'Radiologic examination of the sternoclavicular joint',N'X-ray of the sternoclavicular joint',N'X-ray of the sternoclavicular joint'),
                                (N'72202', NULL, N'Radiologic examination of sacroiliac (SI) joints',N'A detailed image of the spine, as well as the pelvis ',N'X-ray of the sacroiliac (SI) joints'),
                                (N'70030', NULL, N'Radiologic examination, eye, for detection of foreign body',N'X-ray, eye, for detection of foreign body',N'X-ray of the eye')");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DELETE FROM [CptCodes]
                WHERE [CPTCode] IN (
                    N'71047', N'73070', N'73050', N'73650', N'72052', N'70150', N'73523',
                    N'71110', N'73010', N'70360', N'71130', N'72202', N'70030'
                )"
            );
        }
    }
}
