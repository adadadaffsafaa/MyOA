using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init24 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MaintainData",
                columns: table => new
                {
                    Id = table.Column<string>(nullable: false),
                    CreateDateTime = table.Column<DateTime>(nullable: false),
                    Creator = table.Column<string>(nullable: true),
                    Updater = table.Column<string>(nullable: true),
                    UpdateTime = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CostomerName = table.Column<string>(nullable: true),
                    CostomerType = table.Column<string>(nullable: true),
                    Area = table.Column<string>(nullable: true),
                    IsMaintain = table.Column<string>(nullable: true),
                    IsOver = table.Column<string>(nullable: true),
                    MotorCadeName = table.Column<string>(nullable: true),
                    MotorCadeTel = table.Column<string>(nullable: true),
                    BossTel = table.Column<string>(nullable: true),
                    Bussiness = table.Column<string>(nullable: true),
                    ProcessMess = table.Column<string>(nullable: true),
                    DutyMan = table.Column<string>(nullable: true),
                    WorkMan = table.Column<string>(nullable: true),
                    WorkMan1 = table.Column<string>(nullable: true),
                    CarNum = table.Column<string>(nullable: true),
                    CarNumber = table.Column<string>(nullable: true),
                    DriverTel = table.Column<string>(nullable: true),
                    AbnormalType = table.Column<string>(nullable: true),
                    AbnormalTime = table.Column<string>(nullable: true),
                    AbnormalDate = table.Column<string>(nullable: true),
                    MaintainMatter = table.Column<string>(nullable: true),
                    troubleMess = table.Column<string>(nullable: true),
                    maintainMess = table.Column<string>(nullable: true),
                    Q5maintainMess = table.Column<string>(nullable: true),
                    Remarks = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintainData", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MaintainData");
        }
    }
}
