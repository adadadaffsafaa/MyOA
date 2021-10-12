using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init16 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AbnormalDate",
                table: "CarAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AbnormalDuration",
                table: "CarAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AbnormalType",
                table: "CarAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FollowUp",
                table: "CarAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QThreemaintain",
                table: "CarAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "YNAbnormal",
                table: "CarAbnormal",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AbnormalDate",
                table: "CarAbnormal");

            migrationBuilder.DropColumn(
                name: "AbnormalDuration",
                table: "CarAbnormal");

            migrationBuilder.DropColumn(
                name: "AbnormalType",
                table: "CarAbnormal");

            migrationBuilder.DropColumn(
                name: "FollowUp",
                table: "CarAbnormal");

            migrationBuilder.DropColumn(
                name: "QThreemaintain",
                table: "CarAbnormal");

            migrationBuilder.DropColumn(
                name: "YNAbnormal",
                table: "CarAbnormal");
        }
    }
}
