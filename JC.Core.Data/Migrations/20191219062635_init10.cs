using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init10 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropIndex(
                name: "IX_motorcadeinfo_MotorCadeAreaId",
                table: "motorcadeinfo");

            migrationBuilder.AlterColumn<string>(
                name: "MotorCadeAreaId",
                table: "motorcadeinfo",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DistributionAreaId",
                table: "motorcadeinfo",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_motorcadeinfo_DistributionAreaId",
                table: "motorcadeinfo",
                column: "DistributionAreaId");

            migrationBuilder.AddForeignKey(
                name: "FK_motorcadeinfo_DistributionAreas_DistributionAreaId",
                table: "motorcadeinfo",
                column: "DistributionAreaId",
                principalTable: "DistributionAreas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_motorcadeinfo_DistributionAreas_DistributionAreaId",
                table: "motorcadeinfo");

            migrationBuilder.DropIndex(
                name: "IX_motorcadeinfo_DistributionAreaId",
                table: "motorcadeinfo");

            migrationBuilder.DropColumn(
                name: "DistributionAreaId",
                table: "motorcadeinfo");

            migrationBuilder.AlterColumn<string>(
                name: "MotorCadeAreaId",
                table: "motorcadeinfo",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_motorcadeinfo_MotorCadeAreaId",
                table: "motorcadeinfo",
                column: "MotorCadeAreaId");

            migrationBuilder.AddForeignKey(
                name: "FK_motorcadeinfo_DistributionAreas_MotorCadeAreaId",
                table: "motorcadeinfo",
                column: "MotorCadeAreaId",
                principalTable: "DistributionAreas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
