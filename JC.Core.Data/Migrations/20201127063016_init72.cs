using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init72 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "installLevel",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "installLevelRegion",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "installTime",
                table: "CKSIMInfo",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "installLevel",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "installLevelRegion",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "installTime",
                table: "CKSIMInfo");
        }
    }
}
