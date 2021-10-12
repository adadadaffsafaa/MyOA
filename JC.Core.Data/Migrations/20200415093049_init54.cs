using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init54 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CommunicateExperience",
                table: "MaintainData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GPSAddress",
                table: "MaintainData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PartsInfo",
                table: "MaintainData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhotographURL",
                table: "MaintainData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "YNArtificialDestruction",
                table: "MaintainData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "YNReplacementParts",
                table: "MaintainData",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CommunicateExperience",
                table: "MaintainData");

            migrationBuilder.DropColumn(
                name: "GPSAddress",
                table: "MaintainData");

            migrationBuilder.DropColumn(
                name: "PartsInfo",
                table: "MaintainData");

            migrationBuilder.DropColumn(
                name: "PhotographURL",
                table: "MaintainData");

            migrationBuilder.DropColumn(
                name: "YNArtificialDestruction",
                table: "MaintainData");

            migrationBuilder.DropColumn(
                name: "YNReplacementParts",
                table: "MaintainData");
        }
    }
}
