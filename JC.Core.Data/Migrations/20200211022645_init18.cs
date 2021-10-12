using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init18 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Area",
                table: "CarAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CommunicationSituation",
                table: "CarAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FaultDescription",
                table: "CarAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IsFollow",
                table: "CarAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaintainCarefulMatter",
                table: "CarAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Maintainlevel",
                table: "CarAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PersonLiable",
                table: "CarAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Post",
                table: "CarAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ThisContact",
                table: "CarAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "XJStopDays",
                table: "CarAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "thisDriverTel",
                table: "CarAbnormal",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Area",
                table: "CarAbnormal");

            migrationBuilder.DropColumn(
                name: "CommunicationSituation",
                table: "CarAbnormal");

            migrationBuilder.DropColumn(
                name: "FaultDescription",
                table: "CarAbnormal");

            migrationBuilder.DropColumn(
                name: "IsFollow",
                table: "CarAbnormal");

            migrationBuilder.DropColumn(
                name: "MaintainCarefulMatter",
                table: "CarAbnormal");

            migrationBuilder.DropColumn(
                name: "Maintainlevel",
                table: "CarAbnormal");

            migrationBuilder.DropColumn(
                name: "PersonLiable",
                table: "CarAbnormal");

            migrationBuilder.DropColumn(
                name: "Post",
                table: "CarAbnormal");

            migrationBuilder.DropColumn(
                name: "ThisContact",
                table: "CarAbnormal");

            migrationBuilder.DropColumn(
                name: "XJStopDays",
                table: "CarAbnormal");

            migrationBuilder.DropColumn(
                name: "thisDriverTel",
                table: "CarAbnormal");
        }
    }
}
