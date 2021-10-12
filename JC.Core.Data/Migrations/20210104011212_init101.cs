using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init101 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ServiceFeeRecordsId",
                table: "Commission",
                newName: "ForeignKeysId");

            migrationBuilder.RenameColumn(
                name: "InstallPaymentId",
                table: "Commission",
                newName: "CostType");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ForeignKeysId",
                table: "Commission",
                newName: "ServiceFeeRecordsId");

            migrationBuilder.RenameColumn(
                name: "CostType",
                table: "Commission",
                newName: "InstallPaymentId");
        }
    }
}
