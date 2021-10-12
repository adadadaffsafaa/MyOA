using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init31 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ISNYStatement",
                table: "MaintainData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KHAutograph",
                table: "MaintainData",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShareMess",
                table: "MaintainData",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ISNYStatement",
                table: "MaintainData");

            migrationBuilder.DropColumn(
                name: "KHAutograph",
                table: "MaintainData");

            migrationBuilder.DropColumn(
                name: "ShareMess",
                table: "MaintainData");
        }
    }
}
