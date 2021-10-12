using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init85 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "InatallId",
                table: "ServiceFeePayment",
                newName: "InstallId");

            migrationBuilder.RenameColumn(
                name: "InatallId",
                table: "InstallPayment",
                newName: "InstallId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "InstallId",
                table: "ServiceFeePayment",
                newName: "InatallId");

            migrationBuilder.RenameColumn(
                name: "InstallId",
                table: "InstallPayment",
                newName: "InatallId");
        }
    }
}
