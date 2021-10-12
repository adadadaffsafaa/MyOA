using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init28 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CarAbnormal_ID",
                table: "HistoryXJData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MtorCadeInfo_ID",
                table: "HistoryXJData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "XJData_ID",
                table: "HistoryXJData",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CarAbnormal_ID",
                table: "HistoryXJData");

            migrationBuilder.DropColumn(
                name: "MtorCadeInfo_ID",
                table: "HistoryXJData");

            migrationBuilder.DropColumn(
                name: "XJData_ID",
                table: "HistoryXJData");
        }
    }
}
