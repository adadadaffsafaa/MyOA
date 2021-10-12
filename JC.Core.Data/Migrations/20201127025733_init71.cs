using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init71 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InstallPayment",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    Creator = table.Column<string>(maxLength: 36, nullable: true),
                    Updater = table.Column<string>(maxLength: 36, nullable: true),
                    UpdateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    InatallId = table.Column<string>(maxLength: 36, nullable: true),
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
                    BusinessId = table.Column<string>(maxLength: 36, nullable: true),
                    Business = table.Column<string>(maxLength: 20, nullable: true),
                    FirstSignerId = table.Column<string>(maxLength: 36, nullable: true),
                    FirstSigner = table.Column<string>(maxLength: 20, nullable: true),
                    PlatformType = table.Column<string>(maxLength: 100, nullable: true),
                    IsProve = table.Column<bool>(nullable: false),
                    CertificateNo = table.Column<string>(maxLength: 50, nullable: true),
                    ProveStartDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    ProveEndDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    ServiceFee = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    ServiceFeeUnit = table.Column<string>(maxLength: 10, nullable: true),
                    PaymentMode = table.Column<string>(maxLength: 36, nullable: true),
                    CostType = table.Column<string>(maxLength: 36, nullable: true),
                    InstallFee = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    EntryAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    NextTimePayDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    EntryDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    EntryType = table.Column<string>(maxLength: 36, nullable: true),
                    UseState = table.Column<string>(maxLength: 36, nullable: true),
                    UseStateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    ReceivableAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    NotReceivedAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    PreferentialAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    IsApprove = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstallPayment", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ServiceFeePayment",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    Creator = table.Column<string>(maxLength: 36, nullable: true),
                    Updater = table.Column<string>(maxLength: 36, nullable: true),
                    UpdateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    InstallPaymentId = table.Column<string>(maxLength: 36, nullable: true),
                    InatallId = table.Column<string>(maxLength: 36, nullable: true),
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
                    BusinessId = table.Column<string>(maxLength: 36, nullable: true),
                    Business = table.Column<string>(maxLength: 20, nullable: true),
                    FirstSignerId = table.Column<string>(maxLength: 36, nullable: true),
                    FirstSigner = table.Column<string>(maxLength: 20, nullable: true),
                    PlatformType = table.Column<string>(maxLength: 100, nullable: true),
                    IsProve = table.Column<bool>(nullable: false),
                    CertificateNo = table.Column<string>(maxLength: 50, nullable: true),
                    ProveStartDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    ProveEndDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    ServiceFee = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    ServiceFeeUnit = table.Column<string>(maxLength: 10, nullable: true),
                    PaymentMode = table.Column<string>(maxLength: 36, nullable: true),
                    CostType = table.Column<string>(maxLength: 36, nullable: true),
                    EntryAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    StartServiceDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    NextTimePayDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    EntryDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    EntryType = table.Column<string>(maxLength: 36, nullable: true),
                    UseState = table.Column<string>(maxLength: 36, nullable: true),
                    UseStateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Remarks = table.Column<string>(type: "text", nullable: true),
                    ReceivableAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    NotReceivedAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    PreferentialAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    PreferentialMonths = table.Column<int>(nullable: false),
                    IsApprove = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceFeePayment", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InstallPayment");

            migrationBuilder.DropTable(
                name: "ServiceFeePayment");
        }
    }
}
