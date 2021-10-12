using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init124 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Business",
                table: "ServiceFeeBatchPayment",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BusinessId",
                table: "ServiceFeeBatchPayment",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EntryBusiness",
                table: "ServiceFeeBatchPayment",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EntryBusinessId",
                table: "ServiceFeeBatchPayment",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MarketFee",
                table: "ServiceFeeBatchPayment",
                type: "decimal(8,2)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Business",
                table: "ServiceFeeBatchPayment");

            migrationBuilder.DropColumn(
                name: "BusinessId",
                table: "ServiceFeeBatchPayment");

            migrationBuilder.DropColumn(
                name: "EntryBusiness",
                table: "ServiceFeeBatchPayment");

            migrationBuilder.DropColumn(
                name: "EntryBusinessId",
                table: "ServiceFeeBatchPayment");

            migrationBuilder.DropColumn(
                name: "MarketFee",
                table: "ServiceFeeBatchPayment");
        }
    }
}
