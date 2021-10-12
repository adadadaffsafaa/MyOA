using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init27 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaintainDate",
                table: "HistoryXJData");

            migrationBuilder.RenameColumn(
                name: "AbnormalType",
                table: "HistoryXJData",
                newName: "abnormalType");

            migrationBuilder.RenameColumn(
                name: "UserType",
                table: "HistoryXJData",
                newName: "connectMess");

            migrationBuilder.RenameColumn(
                name: "PersonLiable",
                table: "HistoryXJData",
                newName: "XJMan");

            migrationBuilder.RenameColumn(
                name: "MotorCadeInfoId",
                table: "HistoryXJData",
                newName: "XJDate");

            migrationBuilder.RenameColumn(
                name: "JFTwo",
                table: "HistoryXJData",
                newName: "XJAreaName");

            migrationBuilder.RenameColumn(
                name: "JFOne",
                table: "HistoryXJData",
                newName: "LoginName");

            migrationBuilder.RenameColumn(
                name: "ISYNAutograph",
                table: "HistoryXJData",
                newName: "CostomerLevel");

            migrationBuilder.RenameColumn(
                name: "CarAbnormal_Id",
                table: "HistoryXJData",
                newName: "ContactMan");

            migrationBuilder.RenameColumn(
                name: "Area",
                table: "HistoryXJData",
                newName: "Business");

            migrationBuilder.AlterColumn<string>(
                name: "AbnormalDate",
                table: "HistoryXJData",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AbnormalTime",
                table: "HistoryXJData",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AbnormalTime",
                table: "HistoryXJData");

            migrationBuilder.RenameColumn(
                name: "abnormalType",
                table: "HistoryXJData",
                newName: "AbnormalType");

            migrationBuilder.RenameColumn(
                name: "connectMess",
                table: "HistoryXJData",
                newName: "UserType");

            migrationBuilder.RenameColumn(
                name: "XJMan",
                table: "HistoryXJData",
                newName: "PersonLiable");

            migrationBuilder.RenameColumn(
                name: "XJDate",
                table: "HistoryXJData",
                newName: "MotorCadeInfoId");

            migrationBuilder.RenameColumn(
                name: "XJAreaName",
                table: "HistoryXJData",
                newName: "JFTwo");

            migrationBuilder.RenameColumn(
                name: "LoginName",
                table: "HistoryXJData",
                newName: "JFOne");

            migrationBuilder.RenameColumn(
                name: "CostomerLevel",
                table: "HistoryXJData",
                newName: "ISYNAutograph");

            migrationBuilder.RenameColumn(
                name: "ContactMan",
                table: "HistoryXJData",
                newName: "CarAbnormal_Id");

            migrationBuilder.RenameColumn(
                name: "Business",
                table: "HistoryXJData",
                newName: "Area");

            migrationBuilder.AlterColumn<DateTime>(
                name: "AbnormalDate",
                table: "HistoryXJData",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "MaintainDate",
                table: "HistoryXJData",
                nullable: true);
        }
    }
}
