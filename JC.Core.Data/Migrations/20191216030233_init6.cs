using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init6 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "xjuser",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CarNum",
                table: "motorcadeinfo",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "DistributionAreaEntityId",
                table: "motorcadeinfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotorCadeAreaId",
                table: "motorcadeinfo",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_motorcadeinfo_DistributionAreaEntityId",
                table: "motorcadeinfo",
                column: "DistributionAreaEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_motorcadeinfo_DistributionAreas_DistributionAreaEntityId",
                table: "motorcadeinfo",
                column: "DistributionAreaEntityId",
                principalTable: "DistributionAreas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_motorcadeinfo_DistributionAreas_DistributionAreaEntityId",
                table: "motorcadeinfo");

            migrationBuilder.DropIndex(
                name: "IX_motorcadeinfo_DistributionAreaEntityId",
                table: "motorcadeinfo");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "xjuser");

            migrationBuilder.DropColumn(
                name: "CarNum",
                table: "motorcadeinfo");

            migrationBuilder.DropColumn(
                name: "DistributionAreaEntityId",
                table: "motorcadeinfo");

            migrationBuilder.DropColumn(
                name: "MotorCadeAreaId",
                table: "motorcadeinfo");
        }
    }
}
