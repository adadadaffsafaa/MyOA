using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init55 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AbnormalRecord",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(nullable: false),
                    Creator = table.Column<string>(nullable: true),
                    Updater = table.Column<string>(nullable: true),
                    UpdateTime = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    MaintainDataID = table.Column<string>(nullable: true),
                    CarNum = table.Column<string>(nullable: true),
                    FaultType = table.Column<string>(nullable: true),
                    AbnormalType = table.Column<string>(nullable: true),
                    AbnormalSituation = table.Column<string>(nullable: true),
                    NexTimeOfAppointment = table.Column<DateTime>(nullable: true),
                    TechnicalProposal = table.Column<string>(nullable: true),
                    GPSAddress = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AbnormalRecord", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CustomerInfo",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(nullable: false),
                    Creator = table.Column<string>(nullable: true),
                    Updater = table.Column<string>(nullable: true),
                    UpdateTime = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    MaintainDataID = table.Column<string>(nullable: true),
                    XJUserID = table.Column<string>(nullable: true),
                    CommunicateExperience = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerInfo", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AbnormalRecord");

            migrationBuilder.DropTable(
                name: "CustomerInfo");
        }
    }
}
