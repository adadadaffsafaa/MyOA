using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace JC.Core.Data.Migrations
{
    public partial class init76 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Coordinate",
                table: "Install",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "JdDistributeLeafletsTime",
                table: "Install",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JdDistributeLeafletsTimestring",
                table: "Install",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OaOperator",
                table: "Install",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CkCompleteTime",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CkCompleteTimestring",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CkOperator",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PdCoordinate",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PtCompleteTime",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PtCompleteTimestring",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PtOperator",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ShCompleteTime",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShCompleteTimestring",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShCoordinate",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "XTDistributeLeafletsTimestring",
                table: "CKSIMInfo",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Coordinate",
                table: "Install");

            migrationBuilder.DropColumn(
                name: "JdDistributeLeafletsTime",
                table: "Install");

            migrationBuilder.DropColumn(
                name: "JdDistributeLeafletsTimestring",
                table: "Install");

            migrationBuilder.DropColumn(
                name: "OaOperator",
                table: "Install");

            migrationBuilder.DropColumn(
                name: "CkCompleteTime",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "CkCompleteTimestring",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "CkOperator",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "PdCoordinate",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "PtCompleteTime",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "PtCompleteTimestring",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "PtOperator",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "ShCompleteTime",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "ShCompleteTimestring",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "ShCoordinate",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "XTDistributeLeafletsTimestring",
                table: "CKSIMInfo");
        }
    }
}
