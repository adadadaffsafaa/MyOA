using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init120 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EntryBusiness",
                table: "ServiceFeeRecords",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EntryBusinessId",
                table: "ServiceFeeRecords",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EntryBusiness",
                table: "InstallPayment",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EntryBusinessId",
                table: "InstallPayment",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Id",
                table: "FinanceOtherTask",
                maxLength: 36,
                nullable: false,
                oldClrType: typeof(string));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EntryBusiness",
                table: "ServiceFeeRecords");

            migrationBuilder.DropColumn(
                name: "EntryBusinessId",
                table: "ServiceFeeRecords");

            migrationBuilder.DropColumn(
                name: "EntryBusiness",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "EntryBusinessId",
                table: "InstallPayment");

            migrationBuilder.AlterColumn<string>(
                name: "Id",
                table: "FinanceOtherTask",
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 36);
        }
    }
}
