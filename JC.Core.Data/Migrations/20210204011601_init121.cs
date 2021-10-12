using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init121 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EntryBusiness",
                table: "InstallAccount",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EntryBusinessId",
                table: "InstallAccount",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MarketFee",
                table: "InstallAccount",
                type: "decimal(8,2)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EntryBusiness",
                table: "InstallAccount");

            migrationBuilder.DropColumn(
                name: "EntryBusinessId",
                table: "InstallAccount");

            migrationBuilder.DropColumn(
                name: "MarketFee",
                table: "InstallAccount");
        }
    }
}
