using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init139 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CheckStatus",
                table: "Commission",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TerminalID",
                table: "Commission",
                maxLength: 20,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CheckStatus",
                table: "Commission");

            migrationBuilder.DropColumn(
                name: "TerminalID",
                table: "Commission");
        }
    }
}
