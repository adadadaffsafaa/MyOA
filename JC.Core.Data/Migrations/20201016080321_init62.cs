using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init62 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Recorder",
                table: "MaintainData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RecorderTime",
                table: "MaintainData",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Recorder",
                table: "MaintainData");

            migrationBuilder.DropColumn(
                name: "RecorderTime",
                table: "MaintainData");
        }
    }
}
