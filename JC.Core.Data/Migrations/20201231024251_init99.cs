using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init99 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CostType",
                table: "ServiceFeeRecords",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CostType",
                table: "InstallPayment",
                maxLength: 36,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CostType",
                table: "ServiceFeeRecords");

            migrationBuilder.DropColumn(
                name: "CostType",
                table: "InstallPayment");
        }
    }
}
