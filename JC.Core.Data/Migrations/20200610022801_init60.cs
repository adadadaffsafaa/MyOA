using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init60 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SBLX",
                table: "MaintainData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SBTmodel",
                table: "MaintainData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SBType",
                table: "MaintainData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SimNumber",
                table: "MaintainData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SimOther",
                table: "MaintainData",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SBLX",
                table: "MaintainData");

            migrationBuilder.DropColumn(
                name: "SBTmodel",
                table: "MaintainData");

            migrationBuilder.DropColumn(
                name: "SBType",
                table: "MaintainData");

            migrationBuilder.DropColumn(
                name: "SimNumber",
                table: "MaintainData");

            migrationBuilder.DropColumn(
                name: "SimOther",
                table: "MaintainData");
        }
    }
}
