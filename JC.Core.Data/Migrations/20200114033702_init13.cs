using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init13 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {

           
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.RenameTable(
                name: "motorcadeinfo",
                newName: "MotorCadeInfo");

            migrationBuilder.RenameIndex(
                name: "IX_motorcadeinfo_XJUserId",
                table: "MotorCadeInfo",
                newName: "IX_MotorCadeInfo_XJUserId");

            migrationBuilder.RenameIndex(
                name: "IX_motorcadeinfo_DistributionAreaId",
                table: "MotorCadeInfo",
                newName: "IX_MotorCadeInfo_DistributionAreaId");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                maxLength: 36,
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CarAbnormal_MotorCadeInfo_MotorCadeInfoId",
                table: "CarAbnormal",
                column: "MotorCadeInfoId",
                principalTable: "MotorCadeInfo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_carinfo_MotorCadeInfo_MotorCadeInfoId",
                table: "carinfo",
                column: "MotorCadeInfoId",
                principalTable: "MotorCadeInfo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MotorCadeInfo_DistributionAreas_DistributionAreaId",
                table: "MotorCadeInfo",
                column: "DistributionAreaId",
                principalTable: "DistributionAreas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MotorCadeInfo_xjuser_XJUserId",
                table: "MotorCadeInfo",
                column: "XJUserId",
                principalTable: "xjuser",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
