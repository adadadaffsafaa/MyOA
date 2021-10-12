using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init30 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Gttime",
                table: "XJData",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Gttime",
                table: "CarAbnormal",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Gttime",
                table: "XJData");

            migrationBuilder.DropColumn(
                name: "Gttime",
                table: "CarAbnormal");
        }
    }
}
