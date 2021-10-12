using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init123 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CheckStatus",
                table: "ServiceFeeRecords",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MarketFee",
                table: "ServiceFeeRecords",
                type: "decimal(8,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CheckStatus",
                table: "InstallPayment",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MarketFee",
                table: "InstallPayment",
                type: "decimal(8,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HandleStatus",
                table: "FinanceOtherTask",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CommissionPoint",
                table: "Commission",
                type: "decimal(8,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DepartmentFee",
                table: "Commission",
                type: "decimal(8,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EntryBusiness",
                table: "Commission",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EntryBusinessId",
                table: "Commission",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MarketFee",
                table: "Commission",
                type: "decimal(8,2)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CheckStatus",
                table: "ServiceFeeRecords");

            migrationBuilder.DropColumn(
                name: "MarketFee",
                table: "ServiceFeeRecords");

            migrationBuilder.DropColumn(
                name: "CheckStatus",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "MarketFee",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "HandleStatus",
                table: "FinanceOtherTask");

            migrationBuilder.DropColumn(
                name: "CommissionPoint",
                table: "Commission");

            migrationBuilder.DropColumn(
                name: "DepartmentFee",
                table: "Commission");

            migrationBuilder.DropColumn(
                name: "EntryBusiness",
                table: "Commission");

            migrationBuilder.DropColumn(
                name: "EntryBusinessId",
                table: "Commission");

            migrationBuilder.DropColumn(
                name: "MarketFee",
                table: "Commission");
        }
    }
}
