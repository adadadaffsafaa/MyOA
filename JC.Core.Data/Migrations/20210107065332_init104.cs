using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init104 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPayment",
                table: "InstallAccount");

            migrationBuilder.AddColumn<string>(
                name: "PaymentState",
                maxLength: 36,
                table: "InstallAccount",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ReceivedAmount",
                type: "decimal(8,2)",
                table: "InstallAccount",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaymentState",
                table: "InstallAccount");

            migrationBuilder.DropColumn(
                name: "ReceivedAmount",
                table: "InstallAccount");

            migrationBuilder.AddColumn<bool>(
                name: "IsPayment",
                table: "InstallAccount",
                nullable: false,
                defaultValue: false);
        }
    }
}
