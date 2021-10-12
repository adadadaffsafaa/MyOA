using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init92 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ServiceFeePayment");

            migrationBuilder.DropColumn(
                name: "ApproveDateTime",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "CertificateNo",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "CostomerType",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "FrameNumber",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "InstallFee",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "IsApprove",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "IsProve",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "NotReceivedAmount",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "PlatformType",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "ProveEndDate",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "ProveStartDate",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "ReceivableAmount",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "SecondCarNum",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "ServiceFee",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "ServiceFeeUnit",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "SimID",
                table: "InstallPayment");

            migrationBuilder.RenameColumn(
                name: "UseStateDate",
                table: "InstallPayment",
                newName: "FirstSigningTime");

            migrationBuilder.RenameColumn(
                name: "UseState",
                table: "InstallPayment",
                newName: "InstallAccountId");

            migrationBuilder.RenameColumn(
                name: "PaymentMode",
                table: "InstallPayment",
                newName: "DepartmentId");

            migrationBuilder.RenameColumn(
                name: "CostType",
                table: "InstallPayment",
                newName: "BasicInformationId");

            migrationBuilder.RenameColumn(
                name: "Attached",
                table: "InstallPayment",
                newName: "DepartmentName");

            migrationBuilder.CreateTable(
                name: "BasicInformation",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    Creator = table.Column<string>(maxLength: 36, nullable: true),
                    Updater = table.Column<string>(maxLength: 36, nullable: true),
                    UpdateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    InstallId = table.Column<string>(maxLength: 36, nullable: true),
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
                    Remarks = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BasicInformation", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Commission",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    Creator = table.Column<string>(maxLength: 36, nullable: true),
                    Updater = table.Column<string>(maxLength: 36, nullable: true),
                    UpdateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    InstallPaymentId = table.Column<string>(maxLength: 36, nullable: true),
                    ServiceFeeRecordsId = table.Column<string>(maxLength: 36, nullable: true),
                    DepartmentId = table.Column<string>(maxLength: 36, nullable: true),
                    DepartmentName = table.Column<string>(maxLength: 200, nullable: true),
                    CostomerUnit = table.Column<string>(maxLength: 200, nullable: true),
                    CarNum = table.Column<string>(maxLength: 50, nullable: true),
                    BusinessId = table.Column<string>(maxLength: 36, nullable: true),
                    Business = table.Column<string>(maxLength: 20, nullable: true),
                    FirstSignerId = table.Column<string>(maxLength: 36, nullable: true),
                    FirstSigner = table.Column<string>(maxLength: 20, nullable: true),
                    InstallDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    FirstSigningTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    ReceivablesTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    CollectionDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    EntryAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    CommissionAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    DeductionAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    IsCommission = table.Column<bool>(nullable: false),
                    Remarks = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Commission", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InstallAccount",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    Creator = table.Column<string>(maxLength: 36, nullable: true),
                    Updater = table.Column<string>(maxLength: 36, nullable: true),
                    UpdateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    BasicInformationId = table.Column<string>(maxLength: 36, nullable: true),
                    InstallId = table.Column<string>(maxLength: 36, nullable: true),
                    CostomerUnit = table.Column<string>(maxLength: 200, nullable: true),
                    MotorCade = table.Column<string>(maxLength: 100, nullable: true),
                    CarNum = table.Column<string>(maxLength: 50, nullable: true),
                    SelfMadeNumber = table.Column<string>(maxLength: 100, nullable: true),
                    TerminalID = table.Column<string>(maxLength: 20, nullable: true),
                    EquipmentName = table.Column<string>(maxLength: 100, nullable: true),
                    DepartmentId = table.Column<string>(maxLength: 36, nullable: true),
                    DepartmentName = table.Column<string>(maxLength: 200, nullable: true),
                    BusinessId = table.Column<string>(maxLength: 36, nullable: true),
                    Business = table.Column<string>(maxLength: 20, nullable: true),
                    FirstSignerId = table.Column<string>(maxLength: 36, nullable: true),
                    FirstSigner = table.Column<string>(maxLength: 20, nullable: true),
                    FirstSigningTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    InstallDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    PaymentMode = table.Column<string>(maxLength: 36, nullable: true),
                    InstallFee = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    ServiceFee = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    ReceivableAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    NotReceivedAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    IsPayment = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstallAccount", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ServiceFeeRecords",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    Creator = table.Column<string>(maxLength: 36, nullable: true),
                    Updater = table.Column<string>(maxLength: 36, nullable: true),
                    UpdateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    BasicInformationId = table.Column<string>(maxLength: 36, nullable: true),
                    InstallId = table.Column<string>(maxLength: 36, nullable: true),
                    CostomerUnit = table.Column<string>(maxLength: 200, nullable: true),
                    MotorCade = table.Column<string>(maxLength: 100, nullable: true),
                    CarNum = table.Column<string>(maxLength: 50, nullable: true),
                    SelfMadeNumber = table.Column<string>(maxLength: 100, nullable: true),
                    TerminalID = table.Column<string>(maxLength: 20, nullable: true),
                    EquipmentName = table.Column<string>(maxLength: 100, nullable: true),
                    DepartmentId = table.Column<string>(maxLength: 36, nullable: true),
                    DepartmentName = table.Column<string>(maxLength: 200, nullable: true),
                    BusinessId = table.Column<string>(maxLength: 36, nullable: true),
                    Business = table.Column<string>(maxLength: 20, nullable: true),
                    FirstSignerId = table.Column<string>(maxLength: 36, nullable: true),
                    FirstSigner = table.Column<string>(maxLength: 20, nullable: true),
                    FirstSigningTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    InstallDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    EntryAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    EntryDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    EntryType = table.Column<string>(maxLength: 36, nullable: true),
                    NextTimePayDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    PreferentialAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    PreferentialMonths = table.Column<int>(maxLength: 11, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceFeeRecords", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BasicInformation");

            migrationBuilder.DropTable(
                name: "Commission");

            migrationBuilder.DropTable(
                name: "InstallAccount");

            migrationBuilder.DropTable(
                name: "ServiceFeeRecords");

            migrationBuilder.RenameColumn(
                name: "InstallAccountId",
                table: "InstallPayment",
                newName: "UseState");

            migrationBuilder.RenameColumn(
                name: "FirstSigningTime",
                table: "InstallPayment",
                newName: "UseStateDate");

            migrationBuilder.RenameColumn(
                name: "DepartmentName",
                table: "InstallPayment",
                newName: "Attached");

            migrationBuilder.RenameColumn(
                name: "DepartmentId",
                table: "InstallPayment",
                newName: "PaymentMode");

            migrationBuilder.RenameColumn(
                name: "BasicInformationId",
                table: "InstallPayment",
                newName: "CostType");

            migrationBuilder.AddColumn<DateTime>(
                name: "ApproveDateTime",
                table: "InstallPayment",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CertificateNo",
                table: "InstallPayment",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CostomerType",
                table: "InstallPayment",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FrameNumber",
                table: "InstallPayment",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "InstallFee",
                table: "InstallPayment",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsApprove",
                table: "InstallPayment",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsProve",
                table: "InstallPayment",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "NotReceivedAmount",
                table: "InstallPayment",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PlatformType",
                table: "InstallPayment",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ProveEndDate",
                table: "InstallPayment",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ProveStartDate",
                table: "InstallPayment",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ReceivableAmount",
                table: "InstallPayment",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "InstallPayment",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondCarNum",
                table: "InstallPayment",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ServiceFee",
                table: "InstallPayment",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ServiceFeeUnit",
                table: "InstallPayment",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SimID",
                table: "InstallPayment",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ServiceFeePayment",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    ApproveDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    Attached = table.Column<string>(maxLength: 200, nullable: true),
                    Business = table.Column<string>(maxLength: 20, nullable: true),
                    BusinessId = table.Column<string>(maxLength: 36, nullable: true),
                    CarNum = table.Column<string>(maxLength: 50, nullable: true),
                    CertificateNo = table.Column<string>(maxLength: 50, nullable: true),
                    CostType = table.Column<string>(maxLength: 36, nullable: true),
                    CostomerType = table.Column<string>(maxLength: 100, nullable: true),
                    CostomerUnit = table.Column<string>(maxLength: 200, nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    Creator = table.Column<string>(maxLength: 36, nullable: true),
                    EntryAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    EntryDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    EntryType = table.Column<string>(maxLength: 36, nullable: true),
                    EquipmentName = table.Column<string>(maxLength: 100, nullable: true),
                    FirstSigner = table.Column<string>(maxLength: 20, nullable: true),
                    FirstSignerId = table.Column<string>(maxLength: 36, nullable: true),
                    FrameNumber = table.Column<string>(maxLength: 30, nullable: true),
                    InstallDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    InstallId = table.Column<string>(maxLength: 36, nullable: true),
                    InstallPaymentId = table.Column<string>(maxLength: 36, nullable: true),
                    IsApprove = table.Column<bool>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    IsProve = table.Column<bool>(nullable: false),
                    MotorCade = table.Column<string>(maxLength: 100, nullable: true),
                    NextTimePayDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    NotReceivedAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    ParentId = table.Column<string>(maxLength: 36, nullable: true),
                    PaymentMode = table.Column<string>(maxLength: 36, nullable: true),
                    PlatformType = table.Column<string>(maxLength: 100, nullable: true),
                    PreferentialAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    PreferentialMonths = table.Column<int>(maxLength: 11, nullable: false),
                    ProveEndDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    ProveStartDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    ReceivableAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    Remarks = table.Column<string>(type: "text", nullable: true),
                    SecondCarNum = table.Column<string>(maxLength: 50, nullable: true),
                    SelfMadeNumber = table.Column<string>(maxLength: 100, nullable: true),
                    ServiceFee = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    ServiceFeeUnit = table.Column<string>(maxLength: 10, nullable: true),
                    SimID = table.Column<string>(maxLength: 20, nullable: true),
                    StartServiceDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    TerminalID = table.Column<string>(maxLength: 20, nullable: true),
                    UpdateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    Updater = table.Column<string>(maxLength: 36, nullable: true),
                    UseState = table.Column<string>(maxLength: 36, nullable: true),
                    UseStateDate = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceFeePayment", x => x.Id);
                });
        }
    }
}
