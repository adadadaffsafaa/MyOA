using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "JFArea",
                table: "Users",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "XJArea",
                table: "Users",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JFArea",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "XJArea",
                table: "Users");
        }
    }
}
