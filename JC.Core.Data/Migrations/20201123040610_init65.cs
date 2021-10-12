using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init65 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CKSIMInfo",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(nullable: false),
                    Creator = table.Column<string>(nullable: true),
                    Updater = table.Column<string>(nullable: true),
                    UpdateTime = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    InstallID = table.Column<string>(nullable: true),
                    CarNum = table.Column<string>(nullable: true),
                    EquipmentID = table.Column<string>(nullable: true),
                    SimNumber = table.Column<string>(nullable: true),
                    ContractNo = table.Column<string>(nullable: true),
                    CertificateNo = table.Column<string>(nullable: true),
                    SecondCarNum = table.Column<string>(nullable: true),
                    SelfNumbering = table.Column<string>(nullable: true),
                    OilNeedle = table.Column<string>(nullable: true),
                    JFRemarks = table.Column<string>(nullable: true),
                    XTYNDistributeLeaflets = table.Column<string>(nullable: true),
                    JSYNComplete = table.Column<string>(nullable: true),
                    XTYNExamine = table.Column<string>(nullable: true),
                    XMPerson = table.Column<string>(nullable: true),
                    TechnicalService = table.Column<string>(nullable: true),
                    XTDistributeLeafletsTime = table.Column<DateTime>(nullable: true),
                    JFCompleteTime = table.Column<DateTime>(nullable: true),
                    YNPlatform = table.Column<string>(nullable: true),
                    FrameNumber = table.Column<string>(nullable: true),
                    XTReviewTime = table.Column<DateTime>(nullable: true),
                    UpperPlatform = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CKSIMInfo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Install",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(nullable: false),
                    Creator = table.Column<string>(nullable: true),
                    Updater = table.Column<string>(nullable: true),
                    UpdateTime = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    Bussiness = table.Column<string>(nullable: true),
                    CostomerName = table.Column<string>(nullable: true),
                    ContactTel = table.Column<string>(nullable: true),
                    Costomerunit = table.Column<string>(nullable: true),
                    InstallArea = table.Column<string>(nullable: true),
                    InstallAddress = table.Column<string>(nullable: true),
                    CostomerType = table.Column<string>(nullable: true),
                    Equipment = table.Column<string>(nullable: true),
                    RegularAccessories = table.Column<string>(nullable: true),
                    CameraAccessories = table.Column<string>(nullable: true),
                    StorageAccessories = table.Column<string>(nullable: true),
                    InstallationMode = table.Column<string>(nullable: true),
                    InstallationStandard = table.Column<string>(nullable: true),
                    SiteRequirements = table.Column<string>(nullable: true),
                    CustomerPayment = table.Column<string>(nullable: true),
                    PlannedInstallationTime = table.Column<DateTime>(nullable: true),
                    InstalledQuantity = table.Column<int>(nullable: false),
                    Attention = table.Column<string>(nullable: true),
                    XZRemarks = table.Column<string>(nullable: true),
                    XZISTH = table.Column<string>(nullable: true),
                    EquipmentNumber = table.Column<string>(nullable: true),
                    RegularAccessoriesNumber = table.Column<string>(nullable: true),
                    CameraAccessoriesNumber = table.Column<string>(nullable: true),
                    StorageAccessoriesNumber = table.Column<string>(nullable: true),
                    PlannedCSTime = table.Column<DateTime>(nullable: true),
                    CompleteStock = table.Column<bool>(nullable: false),
                    ExpectedArrivalTime = table.Column<DateTime>(nullable: true),
                    CKRemarks = table.Column<string>(nullable: true),
                    CKISTH = table.Column<string>(nullable: true),
                    PlatformName = table.Column<string>(nullable: true),
                    PlatformRequirement = table.Column<string>(nullable: true),
                    NewAndOldCostomer = table.Column<string>(nullable: true),
                    NewAccount = table.Column<string>(nullable: true),
                    JoinAccount = table.Column<string>(nullable: true),
                    JoinPlatform = table.Column<string>(nullable: true),
                    SubjectionMotorcade = table.Column<string>(nullable: true),
                    FrameNumber = table.Column<string>(nullable: true),
                    PlanInstalledQuantity = table.Column<int>(nullable: false),
                    StartInstallationTime = table.Column<DateTime>(nullable: true),
                    StartInstallationTimestring = table.Column<string>(nullable: true),
                    Ordertime = table.Column<DateTime>(nullable: true),
                    Ordertimestring = table.Column<string>(nullable: true),
                    followup = table.Column<string>(nullable: true),
                    Historicalfollowup = table.Column<string>(nullable: true),
                    IsStock = table.Column<string>(nullable: true),
                    IsdistributeLeaflets = table.Column<string>(nullable: true),
                    OnThePlatform = table.Column<string>(nullable: true),
                    PTRemarks = table.Column<string>(nullable: true),
                    PTISTH = table.Column<string>(nullable: true),
                    SecondCarNum = table.Column<string>(nullable: true),
                    SelfMadeNumber = table.Column<string>(nullable: true),
                    TerminalID = table.Column<string>(nullable: true),
                    PlatformType = table.Column<string>(nullable: true),
                    IsProve = table.Column<bool>(nullable: false),
                    ProveStartDate = table.Column<DateTime>(nullable: true),
                    ProveEndDate = table.Column<DateTime>(nullable: true),
                    ServiceFee = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    ServiceFeeUnit = table.Column<string>(nullable: true),
                    PaymentMode = table.Column<string>(nullable: true),
                    InstallFee = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    EntryAmount = table.Column<decimal>(nullable: true),
                    NextTimePayDate = table.Column<DateTime>(nullable: true),
                    EntryDate = table.Column<DateTime>(nullable: true),
                    EntryType = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Install", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "parts",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(nullable: false),
                    Creator = table.Column<string>(nullable: true),
                    Updater = table.Column<string>(nullable: true),
                    UpdateTime = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    PartsName = table.Column<string>(nullable: true),
                    PartsNum = table.Column<string>(nullable: true),
                    PartsType = table.Column<string>(nullable: true),
                    InstallID = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_parts", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CKSIMInfo");

            migrationBuilder.DropTable(
                name: "Install");

            migrationBuilder.DropTable(
                name: "parts");
        }
    }
}
