using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init63 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PartsInfo",
                table: "HistoryMaintainData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Recorder",
                table: "HistoryMaintainData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RecorderTime",
                table: "HistoryMaintainData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SBLX",
                table: "HistoryMaintainData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SBTmodel",
                table: "HistoryMaintainData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SBType",
                table: "HistoryMaintainData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SimNumber",
                table: "HistoryMaintainData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TechnicalProposal",
                table: "HistoryMaintainData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "YNReplacementParts",
                table: "HistoryMaintainData",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PartsInfo",
                table: "HistoryMaintainData");

            migrationBuilder.DropColumn(
                name: "Recorder",
                table: "HistoryMaintainData");

            migrationBuilder.DropColumn(
                name: "RecorderTime",
                table: "HistoryMaintainData");

            migrationBuilder.DropColumn(
                name: "SBLX",
                table: "HistoryMaintainData");

            migrationBuilder.DropColumn(
                name: "SBTmodel",
                table: "HistoryMaintainData");

            migrationBuilder.DropColumn(
                name: "SBType",
                table: "HistoryMaintainData");

            migrationBuilder.DropColumn(
                name: "SimNumber",
                table: "HistoryMaintainData");

            migrationBuilder.DropColumn(
                name: "TechnicalProposal",
                table: "HistoryMaintainData");

            migrationBuilder.DropColumn(
                name: "YNReplacementParts",
                table: "HistoryMaintainData");
        }
    }
}
