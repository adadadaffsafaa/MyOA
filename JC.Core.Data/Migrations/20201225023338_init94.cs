using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init94 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BatchId",
                table: "ServiceFeeRecords",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "ServiceFeeRecords",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BatchId",
                table: "InstallPayment",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "InstallPayment",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BatchId",
                table: "InstallAccount",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "InstallAccount",
                type: "text",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BatchId",
                table: "ServiceFeeRecords");

            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "ServiceFeeRecords");

            migrationBuilder.DropColumn(
                name: "BatchId",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "BatchId",
                table: "InstallAccount");

            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "InstallAccount");
        }
    }
}
