using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init52 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Isfirst",
                table: "yjcar",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "Lastoilmax",
                table: "yjcar",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "Lastoilmaxdate",
                table: "yjcar",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "Lasttime",
                table: "yjcar",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Oilstate",
                table: "yjcar",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "SimId",
                table: "yjcar",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Unoilnum",
                table: "yjcar",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "Unstartime",
                table: "yjcar",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "OilAbnormal",
                columns: table => new
                {
                    Id = table.Column<string>(nullable: false),
                    CreateDateTime = table.Column<DateTime>(nullable: false),
                    Creator = table.Column<string>(nullable: true),
                    Updater = table.Column<string>(nullable: true),
                    UpdateTime = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    SimId = table.Column<string>(nullable: true),
                    CarNum = table.Column<string>(nullable: true),
                    OwnNo = table.Column<string>(nullable: true),
                    OilUnusual = table.Column<int>(nullable: false),
                    MotorCadeName = table.Column<string>(nullable: true),
                    Region = table.Column<string>(nullable: true),
                    Reply = table.Column<string>(nullable: true),
                    HandleType = table.Column<int>(nullable: false),
                    StartTime = table.Column<DateTime>(nullable: false),
                    UserLogin = table.Column<string>(nullable: true),
                    Disposer = table.Column<string>(nullable: true),
                    Bossphone = table.Column<string>(nullable: true),
                    Longitude = table.Column<decimal>(nullable: false),
                    Latitude = table.Column<decimal>(nullable: false),
                    EndTime = table.Column<DateTime>(nullable: false),
                    DisposeData = table.Column<DateTime>(nullable: false),
                    IsHandle = table.Column<bool>(nullable: false),
                    Remarks = table.Column<string>(nullable: true),
                    Type = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OilAbnormal", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OilAbnormal");

            migrationBuilder.DropColumn(
                name: "Isfirst",
                table: "yjcar");

            migrationBuilder.DropColumn(
                name: "Lastoilmax",
                table: "yjcar");

            migrationBuilder.DropColumn(
                name: "Lastoilmaxdate",
                table: "yjcar");

            migrationBuilder.DropColumn(
                name: "Lasttime",
                table: "yjcar");

            migrationBuilder.DropColumn(
                name: "Oilstate",
                table: "yjcar");

            migrationBuilder.DropColumn(
                name: "SimId",
                table: "yjcar");

            migrationBuilder.DropColumn(
                name: "Unoilnum",
                table: "yjcar");

            migrationBuilder.DropColumn(
                name: "Unstartime",
                table: "yjcar");
        }
    }
}
