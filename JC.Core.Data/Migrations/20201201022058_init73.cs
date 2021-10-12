using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init73 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Iscomplete",
                table: "Install",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Iscomplete",
                table: "Install");
        }
    }
}
