using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init119 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FinanceOtherTask",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    Creator = table.Column<string>(maxLength: 36, nullable: true),
                    Updater = table.Column<string>(maxLength: 36, nullable: true),
                    UpdateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    InstallId = table.Column<string>(maxLength: 36, nullable: true),
                    InstallationMode = table.Column<string>(maxLength: 36, nullable: true),
                    CarNum = table.Column<string>(maxLength: 50, nullable: true),
                    SecondCarNum = table.Column<string>(maxLength: 50, nullable: true),
                    SelfMadeNumber = table.Column<string>(maxLength: 100, nullable: true),
                    CostomerUnit = table.Column<string>(maxLength: 200, nullable: true),
                    CostomerType = table.Column<string>(maxLength: 100, nullable: true),
                    SimID = table.Column<string>(maxLength: 20, nullable: true),
                    TerminalID = table.Column<string>(maxLength: 20, nullable: true),
                    FrameNumber = table.Column<string>(maxLength: 30, nullable: true),
                    MotorCade = table.Column<string>(maxLength: 100, nullable: true),
                    EquipmentName = table.Column<string>(maxLength: 100, nullable: true),
                    InstallDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DepartmentId = table.Column<string>(maxLength: 36, nullable: true),
                    DepartmentName = table.Column<string>(maxLength: 200, nullable: true),
                    BusinessId = table.Column<string>(maxLength: 36, nullable: true),
                    Business = table.Column<string>(maxLength: 20, nullable: true),
                    EntryBusinessId = table.Column<string>(maxLength: 36, nullable: true),
                    EntryBusiness = table.Column<string>(maxLength: 20, nullable: true),
                    FirstSignerId = table.Column<string>(maxLength: 36, nullable: true),
                    FirstSigner = table.Column<string>(maxLength: 20, nullable: true),
                    FirstSigningTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    PlatformType = table.Column<string>(maxLength: 100, nullable: true),
                    ServiceFee = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    ServiceFeeUnit = table.Column<string>(maxLength: 10, nullable: true),
                    PaymentMode = table.Column<string>(maxLength: 36, nullable: true),
                    InstallFee = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    ThisTimePayDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    NextTimePayDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    LastPayDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UseState = table.Column<string>(maxLength: 36, nullable: true),
                    UseStateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    ContactMode = table.Column<string>(maxLength: 36, nullable: true),
                    MarketFee = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    IsOnAccount = table.Column<bool>(nullable: false),
                    IsRead = table.Column<bool>(nullable: false),
                    Remarks = table.Column<string>(type: "text", nullable: true),
                    ModifiedContents = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinanceOtherTask", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FinanceOtherTask");
        }
    }
}
