using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init77 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "PtStartTime",
                table: "Install",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PtTreatment",
                table: "Install",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ShStartTime",
                table: "Install",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PtStartTime",
                table: "Install");

            migrationBuilder.DropColumn(
                name: "PtTreatment",
                table: "Install");

            migrationBuilder.DropColumn(
                name: "ShStartTime",
                table: "Install");
        }
    }
}
