using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init26 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MotorCadeid",
                table: "XJData",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "HistoryXJData",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(nullable: false),
                    Creator = table.Column<string>(nullable: true),
                    Updater = table.Column<string>(nullable: true),
                    UpdateTime = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    Area = table.Column<string>(nullable: true),
                    CostomerName = table.Column<string>(nullable: true),
                    CostomerType = table.Column<string>(nullable: true),
                    UserType = table.Column<string>(nullable: true),
                    MotorCadeInfoId = table.Column<string>(nullable: true),
                    MotorCadeName = table.Column<string>(nullable: true),
                    CarNum = table.Column<string>(nullable: true),
                    CarNumber = table.Column<string>(nullable: true),
                    AbnormalType = table.Column<string>(nullable: true),
                    AbnormalDate = table.Column<DateTime>(nullable: true),
                    troubleMess = table.Column<string>(nullable: true),
                    MaintainDate = table.Column<DateTime>(nullable: true),
                    PersonLiable = table.Column<string>(nullable: true),
                    JFOne = table.Column<string>(nullable: true),
                    JFTwo = table.Column<string>(nullable: true),
                    ISYNAutograph = table.Column<string>(nullable: true),
                    Remarks = table.Column<string>(nullable: true),
                    ContactTel = table.Column<string>(nullable: true),
                    CarAbnormal_Id = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistoryXJData", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HistoryXJData");

            migrationBuilder.DropColumn(
                name: "MotorCadeid",
                table: "XJData");
        }
    }
}
