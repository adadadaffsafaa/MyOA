using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init4 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_XJUser",
                table: "XJUser");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MotorCadeInfo",
                table: "MotorCadeInfo");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CostomerType",
                table: "CostomerType");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CarInfo",
                table: "CarInfo");

            migrationBuilder.DropColumn(
                name: "BossTel",
                table: "MotorCadeInfo");

            migrationBuilder.DropColumn(
                name: "Business",
                table: "MotorCadeInfo");

            migrationBuilder.DropColumn(
                name: "CostomerName",
                table: "MotorCadeInfo");

            migrationBuilder.DropColumn(
                name: "Area",
                table: "CostomerType");

            migrationBuilder.DropColumn(
                name: "BossTel",
                table: "CostomerType");

            migrationBuilder.DropColumn(
                name: "Business",
                table: "CostomerType");

            migrationBuilder.DropColumn(
                name: "CostomerName",
                table: "CostomerType");

            migrationBuilder.DropColumn(
                name: "JFAreaName",
                table: "CostomerType");

            migrationBuilder.DropColumn(
                name: "LoginName",
                table: "CostomerType");

            migrationBuilder.DropColumn(
                name: "XJAreaName",
                table: "CostomerType");

            migrationBuilder.DropColumn(
                name: "Area",
                table: "CarInfo");

            migrationBuilder.DropColumn(
                name: "BossTel",
                table: "CarInfo");

            migrationBuilder.RenameTable(
                name: "XJUser",
                newName: "xjuser");

            migrationBuilder.RenameTable(
                name: "MotorCadeInfo",
                newName: "motorcadeinfo");

            migrationBuilder.RenameTable(
                name: "CostomerType",
                newName: "costomertype");

            migrationBuilder.RenameTable(
                name: "CarInfo",
                newName: "carinfo");

            migrationBuilder.RenameColumn(
                name: "XJAreaName",
                table: "xjuser",
                newName: "UserType");

            migrationBuilder.RenameColumn(
                name: "JFAreaName",
                table: "xjuser",
                newName: "ServiceStandard");

            migrationBuilder.RenameColumn(
                name: "CostomerType",
                table: "xjuser",
                newName: "CostomerTypeId");

            migrationBuilder.RenameColumn(
                name: "Area",
                table: "xjuser",
                newName: "CBLAccount");

            migrationBuilder.RenameColumn(
                name: "ServiceModel",
                table: "motorcadeinfo",
                newName: "XJUserId");

            migrationBuilder.RenameColumn(
                name: "CostomerType",
                table: "motorcadeinfo",
                newName: "CBLId");

            migrationBuilder.RenameColumn(
                name: "XJAreaName",
                table: "carinfo",
                newName: "TerminalID");

            migrationBuilder.RenameColumn(
                name: "LoginName",
                table: "carinfo",
                newName: "SimID");

            migrationBuilder.RenameColumn(
                name: "JFAreaName",
                table: "carinfo",
                newName: "MotorCadeInfoId");

            migrationBuilder.RenameColumn(
                name: "CostomerType",
                table: "carinfo",
                newName: "CarNumber");

            migrationBuilder.RenameColumn(
                name: "CostomerName",
                table: "carinfo",
                newName: "CarNum");

            migrationBuilder.RenameColumn(
                name: "Business",
                table: "carinfo",
                newName: "CBLId");

            migrationBuilder.AlterColumn<string>(
                name: "CostomerTypeId",
                table: "xjuser",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "XJUserId",
                table: "motorcadeinfo",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MotorCadeInfoId",
                table: "carinfo",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_xjuser",
                table: "xjuser",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_motorcadeinfo",
                table: "motorcadeinfo",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_costomertype",
                table: "costomertype",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_carinfo",
                table: "carinfo",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_xjuser_CostomerTypeId",
                table: "xjuser",
                column: "CostomerTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_motorcadeinfo_XJUserId",
                table: "motorcadeinfo",
                column: "XJUserId");

            migrationBuilder.CreateIndex(
                name: "IX_carinfo_MotorCadeInfoId",
                table: "carinfo",
                column: "MotorCadeInfoId");

            migrationBuilder.AddForeignKey(
                name: "FK_carinfo_motorcadeinfo_MotorCadeInfoId",
                table: "carinfo",
                column: "MotorCadeInfoId",
                principalTable: "motorcadeinfo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_motorcadeinfo_xjuser_XJUserId",
                table: "motorcadeinfo",
                column: "XJUserId",
                principalTable: "xjuser",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_xjuser_costomertype_CostomerTypeId",
                table: "xjuser",
                column: "CostomerTypeId",
                principalTable: "costomertype",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropForeignKey(
                name: "FK_motorcadeinfo_xjuser_XJUserId",
                table: "motorcadeinfo");

            migrationBuilder.DropForeignKey(
                name: "FK_xjuser_costomertype_CostomerTypeId",
                table: "xjuser");

            migrationBuilder.DropPrimaryKey(
                name: "PK_xjuser",
                table: "xjuser");

            migrationBuilder.DropIndex(
                name: "IX_xjuser_CostomerTypeId",
                table: "xjuser");

            migrationBuilder.DropPrimaryKey(
                name: "PK_motorcadeinfo",
                table: "motorcadeinfo");

            migrationBuilder.DropIndex(
                name: "IX_motorcadeinfo_XJUserId",
                table: "motorcadeinfo");

            migrationBuilder.DropPrimaryKey(
                name: "PK_costomertype",
                table: "costomertype");

            migrationBuilder.DropPrimaryKey(
                name: "PK_carinfo",
                table: "carinfo");

            migrationBuilder.DropIndex(
                name: "IX_carinfo_MotorCadeInfoId",
                table: "carinfo");

            migrationBuilder.RenameTable(
                name: "xjuser",
                newName: "XJUser");

            migrationBuilder.RenameTable(
                name: "motorcadeinfo",
                newName: "MotorCadeInfo");

            migrationBuilder.RenameTable(
                name: "costomertype",
                newName: "CostomerType");

            migrationBuilder.RenameTable(
                name: "carinfo",
                newName: "CarInfo");

            migrationBuilder.RenameColumn(
                name: "UserType",
                table: "XJUser",
                newName: "XJAreaName");

            migrationBuilder.RenameColumn(
                name: "ServiceStandard",
                table: "XJUser",
                newName: "JFAreaName");

            migrationBuilder.RenameColumn(
                name: "CostomerTypeId",
                table: "XJUser",
                newName: "CostomerType");

            migrationBuilder.RenameColumn(
                name: "CBLAccount",
                table: "XJUser",
                newName: "Area");

            migrationBuilder.RenameColumn(
                name: "XJUserId",
                table: "MotorCadeInfo",
                newName: "ServiceModel");

            migrationBuilder.RenameColumn(
                name: "CBLId",
                table: "MotorCadeInfo",
                newName: "CostomerType");

            migrationBuilder.RenameColumn(
                name: "TerminalID",
                table: "CarInfo",
                newName: "XJAreaName");

            migrationBuilder.RenameColumn(
                name: "SimID",
                table: "CarInfo",
                newName: "LoginName");

            migrationBuilder.RenameColumn(
                name: "MotorCadeInfoId",
                table: "CarInfo",
                newName: "JFAreaName");

            migrationBuilder.RenameColumn(
                name: "CarNumber",
                table: "CarInfo",
                newName: "CostomerType");

            migrationBuilder.RenameColumn(
                name: "CarNum",
                table: "CarInfo",
                newName: "CostomerName");

            migrationBuilder.RenameColumn(
                name: "CBLId",
                table: "CarInfo",
                newName: "Business");

            migrationBuilder.AlterColumn<string>(
                name: "CostomerType",
                table: "XJUser",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ServiceModel",
                table: "MotorCadeInfo",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BossTel",
                table: "MotorCadeInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Business",
                table: "MotorCadeInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CostomerName",
                table: "MotorCadeInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Area",
                table: "CostomerType",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BossTel",
                table: "CostomerType",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Business",
                table: "CostomerType",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CostomerName",
                table: "CostomerType",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JFAreaName",
                table: "CostomerType",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LoginName",
                table: "CostomerType",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "XJAreaName",
                table: "CostomerType",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "JFAreaName",
                table: "CarInfo",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Area",
                table: "CarInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BossTel",
                table: "CarInfo",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_XJUser",
                table: "XJUser",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MotorCadeInfo",
                table: "MotorCadeInfo",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CostomerType",
                table: "CostomerType",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CarInfo",
                table: "CarInfo",
                column: "Id");
        }
    }
}
