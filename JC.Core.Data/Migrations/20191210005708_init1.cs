using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Post",
                table: "Users",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostName",
                table: "Users",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CarInfo",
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
                    LoginName = table.Column<string>(nullable: true),
                    Area = table.Column<string>(nullable: true),
                    BossTel = table.Column<string>(nullable: true),
                    Business = table.Column<string>(nullable: true),
                    XJAreaName = table.Column<string>(nullable: true),
                    JFAreaName = table.Column<string>(nullable: true),
                    Remarks = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarInfo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CostomerType",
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
                    LoginName = table.Column<string>(nullable: true),
                    Area = table.Column<string>(nullable: true),
                    BossTel = table.Column<string>(nullable: true),
                    Business = table.Column<string>(nullable: true),
                    XJAreaName = table.Column<string>(nullable: true),
                    JFAreaName = table.Column<string>(nullable: true),
                    Remarks = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CostomerType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DistributionAreas",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(nullable: false),
                    Creator = table.Column<string>(nullable: true),
                    Updater = table.Column<string>(nullable: true),
                    UpdateTime = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    AreaName = table.Column<string>(maxLength: 100, nullable: false),
                    XJAreaName = table.Column<string>(maxLength: 100, nullable: true),
                    JFAreaName = table.Column<string>(maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DistributionAreas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MotorCadeInfo",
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
                    ServiceModel = table.Column<string>(nullable: true),
                    BossTel = table.Column<string>(nullable: true),
                    Business = table.Column<string>(nullable: true),
                    MotorCadeName = table.Column<string>(nullable: true),
                    MotorCadeTel = table.Column<string>(nullable: true),
                    MotorCadeArea = table.Column<string>(nullable: true),
                    Remarks = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MotorCadeInfo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "XJData",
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
                    LoginName = table.Column<string>(nullable: true),
                    Area = table.Column<string>(nullable: true),
                    BossTel = table.Column<string>(nullable: true),
                    Business = table.Column<string>(nullable: true),
                    XJAreaName = table.Column<string>(nullable: true),
                    JFAreaName = table.Column<string>(nullable: true),
                    Remarks = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_XJData", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "XJUser",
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
                    LoginName = table.Column<string>(nullable: true),
                    Area = table.Column<string>(nullable: true),
                    BossTel = table.Column<string>(nullable: true),
                    Business = table.Column<string>(nullable: true),
                    XJAreaName = table.Column<string>(nullable: true),
                    JFAreaName = table.Column<string>(nullable: true),
                    Remarks = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_XJUser", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CarInfo");

            migrationBuilder.DropTable(
                name: "CostomerType");

            migrationBuilder.DropTable(
                name: "DistributionAreas");

            migrationBuilder.DropTable(
                name: "MotorCadeInfo");

            migrationBuilder.DropTable(
                name: "XJData");

            migrationBuilder.DropTable(
                name: "XJUser");

            migrationBuilder.DropColumn(
                name: "Post",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PostName",
                table: "Users");
        }
    }
}
