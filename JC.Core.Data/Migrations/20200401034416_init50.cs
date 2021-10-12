using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init50 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CBL_AccountId",
                table: "yjcar",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CBL_MotorcadeId",
                table: "yjcar",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CBL_AccountId",
                table: "yjcar");

            migrationBuilder.DropColumn(
                name: "CBL_MotorcadeId",
                table: "yjcar");
        }
    }
}
