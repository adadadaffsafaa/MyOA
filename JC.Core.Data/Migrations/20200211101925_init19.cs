using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init19 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Post",
                table: "CarAbnormal",
                newName: "JFTwo");

            migrationBuilder.AddColumn<string>(
                name: "JFOne",
                table: "CarAbnormal",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JFOne",
                table: "CarAbnormal");

            migrationBuilder.RenameColumn(
                name: "JFTwo",
                table: "CarAbnormal",
                newName: "Post");
        }
    }
}
