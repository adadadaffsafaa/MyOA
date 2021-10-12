using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init98 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "YNConsult",
                table: "Install",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "YNUnlocking",
                table: "Install",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "YNConsult",
                table: "Install");

            migrationBuilder.DropColumn(
                name: "YNUnlocking",
                table: "Install");
        }
    }
}
