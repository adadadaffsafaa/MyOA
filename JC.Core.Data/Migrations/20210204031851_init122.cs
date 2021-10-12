using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init122 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Business",
                table: "InstallBatchPayment",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BusinessId",
                table: "InstallBatchPayment",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EntryBusiness",
                table: "InstallBatchPayment",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EntryBusinessId",
                table: "InstallBatchPayment",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MarketFee",
                table: "InstallBatchPayment",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Business",
                table: "InstallBatchAccount",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BusinessId",
                table: "InstallBatchAccount",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EntryBusiness",
                table: "InstallBatchAccount",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EntryBusinessId",
                table: "InstallBatchAccount",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MarketFee",
                table: "InstallBatchAccount",
                type: "decimal(8,2)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Business",
                table: "InstallBatchPayment");

            migrationBuilder.DropColumn(
                name: "BusinessId",
                table: "InstallBatchPayment");

            migrationBuilder.DropColumn(
                name: "EntryBusiness",
                table: "InstallBatchPayment");

            migrationBuilder.DropColumn(
                name: "EntryBusinessId",
                table: "InstallBatchPayment");

            migrationBuilder.DropColumn(
                name: "MarketFee",
                table: "InstallBatchPayment");

            migrationBuilder.DropColumn(
                name: "Business",
                table: "InstallBatchAccount");

            migrationBuilder.DropColumn(
                name: "BusinessId",
                table: "InstallBatchAccount");

            migrationBuilder.DropColumn(
                name: "EntryBusiness",
                table: "InstallBatchAccount");

            migrationBuilder.DropColumn(
                name: "EntryBusinessId",
                table: "InstallBatchAccount");

            migrationBuilder.DropColumn(
                name: "MarketFee",
                table: "InstallBatchAccount");
        }
    }
}
