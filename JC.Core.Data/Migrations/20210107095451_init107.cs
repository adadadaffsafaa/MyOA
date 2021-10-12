using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init107 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Enclosure",
                table: "Install",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HYZLSFBQ",
                table: "Install",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Enclosure",
                table: "Install");

            migrationBuilder.DropColumn(
                name: "HYZLSFBQ",
                table: "Install");
        }
    }
}
