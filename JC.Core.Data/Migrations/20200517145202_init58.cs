using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init58 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "DeclineOil",
                table: "yjcar",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "DeclineTime",
                table: "yjcar",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RiseOil",
                table: "yjcar",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "RiseTime",
                table: "yjcar",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeclineOil",
                table: "yjcar");

            migrationBuilder.DropColumn(
                name: "DeclineTime",
                table: "yjcar");

            migrationBuilder.DropColumn(
                name: "RiseOil",
                table: "yjcar");

            migrationBuilder.DropColumn(
                name: "RiseTime",
                table: "yjcar");
        }
    }
}
