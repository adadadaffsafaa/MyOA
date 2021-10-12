using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init56 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Area",
                table: "OilAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FollowUp",
                table: "OilAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Gttime",
                table: "OilAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IsFollow",
                table: "OilAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IsMaintain",
                table: "OilAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JFOne",
                table: "OilAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JFTwo",
                table: "OilAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaintainCarefulMatter",
                table: "OilAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "MaintainDate",
                table: "OilAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Maintainlevel",
                table: "OilAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PersonLiable",
                table: "OilAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QThreemaintain",
                table: "OilAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ThisContact",
                table: "OilAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "thisDriverTel",
                table: "OilAbnormal",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Area",
                table: "OilAbnormal");

            migrationBuilder.DropColumn(
                name: "FollowUp",
                table: "OilAbnormal");

            migrationBuilder.DropColumn(
                name: "Gttime",
                table: "OilAbnormal");

            migrationBuilder.DropColumn(
                name: "IsFollow",
                table: "OilAbnormal");

            migrationBuilder.DropColumn(
                name: "IsMaintain",
                table: "OilAbnormal");

            migrationBuilder.DropColumn(
                name: "JFOne",
                table: "OilAbnormal");

            migrationBuilder.DropColumn(
                name: "JFTwo",
                table: "OilAbnormal");

            migrationBuilder.DropColumn(
                name: "MaintainCarefulMatter",
                table: "OilAbnormal");

            migrationBuilder.DropColumn(
                name: "MaintainDate",
                table: "OilAbnormal");

            migrationBuilder.DropColumn(
                name: "Maintainlevel",
                table: "OilAbnormal");

            migrationBuilder.DropColumn(
                name: "PersonLiable",
                table: "OilAbnormal");

            migrationBuilder.DropColumn(
                name: "QThreemaintain",
                table: "OilAbnormal");

            migrationBuilder.DropColumn(
                name: "ThisContact",
                table: "OilAbnormal");

            migrationBuilder.DropColumn(
                name: "thisDriverTel",
                table: "OilAbnormal");
        }
    }
}
