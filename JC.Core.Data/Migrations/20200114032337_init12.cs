using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init12 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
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
                name: "Id",
                table: "XJData",
                maxLength: 36,
                nullable: false,
                oldClrType: typeof(string));










           

            

           
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

            
        }
    }
}
