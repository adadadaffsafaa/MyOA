using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init111 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "YNCKStockUp",
                table: "Install",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "YNTechnologyScene",
                table: "Install",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "YNCKStockUp",
                table: "Install");

            migrationBuilder.DropColumn(
                name: "YNTechnologyScene",
                table: "Install");
        }
    }
}
