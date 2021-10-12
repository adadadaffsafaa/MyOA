using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init21 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ReasonChange",
                table: "xjuser",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReasonChange",
                table: "carinfo",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReasonChange",
                table: "xjuser");

            migrationBuilder.DropColumn(
                name: "ReasonChange",
                table: "carinfo");
        }
    }
}
