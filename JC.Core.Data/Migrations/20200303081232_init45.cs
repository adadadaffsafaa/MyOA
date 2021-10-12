using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init45 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ThisContact",
                table: "HistoryMaintainData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "thisDriverTel",
                table: "HistoryMaintainData",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ThisContact",
                table: "HistoryMaintainData");

            migrationBuilder.DropColumn(
                name: "thisDriverTel",
                table: "HistoryMaintainData");
        }
    }
}
