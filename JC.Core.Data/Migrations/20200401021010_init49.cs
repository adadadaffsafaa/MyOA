using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init49 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "yjcar",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(nullable: false),
                    Creator = table.Column<string>(nullable: true),
                    Updater = table.Column<string>(nullable: true),
                    UpdateTime = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    TerminalId = table.Column<string>(nullable: true),
                    CarNum = table.Column<string>(nullable: true),
                    SelfMadeNumber = table.Column<string>(nullable: true),
                    DrivePhoneNum = table.Column<string>(nullable: true),
                    TankLong = table.Column<decimal>(nullable: false),
                    TankWide = table.Column<decimal>(nullable: false),
                    TankHigh = table.Column<decimal>(nullable: false),
                    IsNeedle = table.Column<bool>(nullable: false),
                    IsPumpCar = table.Column<bool>(nullable: false),
                    Account = table.Column<string>(nullable: true),
                    MotorcadeName = table.Column<string>(nullable: true),
                    YjCarnumber = table.Column<int>(nullable: false),
                    CustomerType = table.Column<string>(nullable: true),
                    CustomerLevel = table.Column<string>(nullable: true),
                    Region = table.Column<string>(nullable: true),
                    MotorcadeContacts = table.Column<string>(nullable: true),
                    BoosPhoneNum = table.Column<string>(nullable: true),
                    Business = table.Column<string>(nullable: true),
                    CommunicateDays = table.Column<int>(nullable: false),
                    MaintainDays = table.Column<int>(nullable: false),
                    Remarks = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_yjcar", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "yjcar");
        }
    }
}
