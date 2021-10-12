using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init96 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InstallBatchAccount",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    Creator = table.Column<string>(maxLength: 36, nullable: true),
                    Updater = table.Column<string>(maxLength: 36, nullable: true),
                    UpdateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    BasicInformationIds = table.Column<string>(type: "text", nullable: true),
                    CarNums = table.Column<string>(type: "text", nullable: true),
                    Remarks = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstallBatchAccount", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InstallBatchPayment",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    Creator = table.Column<string>(maxLength: 36, nullable: true),
                    Updater = table.Column<string>(maxLength: 36, nullable: true),
                    UpdateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    ReceivableAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    EntryAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    EntryDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    EntryType = table.Column<string>(maxLength: 36, nullable: true),
                    PreferentialAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    InstallAccountIds = table.Column<string>(type: "text", nullable: true),
                    CarNums = table.Column<string>(type: "text", nullable: true),
                    Remarks = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstallBatchPayment", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ServiceFeeBatchPayment",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    Creator = table.Column<string>(maxLength: 36, nullable: true),
                    Updater = table.Column<string>(maxLength: 36, nullable: true),
                    UpdateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    ReceivableAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    EntryAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    EntryDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    EntryType = table.Column<string>(maxLength: 36, nullable: true),
                    PreferentialAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    PreferentialMonths = table.Column<int>(nullable: false),
                    BasicInformationIds = table.Column<string>(type: "text", nullable: true),
                    CarNums = table.Column<string>(type: "text", nullable: true),
                    Remarks = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceFeeBatchPayment", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InstallBatchAccount");

            migrationBuilder.DropTable(
                name: "InstallBatchPayment");

            migrationBuilder.DropTable(
                name: "ServiceFeeBatchPayment");
        }
    }
}
