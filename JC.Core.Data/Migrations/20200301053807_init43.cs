using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init43 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ThisContact",
                table: "MaintainData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "thisDriverTel",
                table: "MaintainData",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ThisContact",
                table: "MaintainData");

            migrationBuilder.DropColumn(
                name: "thisDriverTel",
                table: "MaintainData");
        }
    }
}
