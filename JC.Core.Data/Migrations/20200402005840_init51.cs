using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init51 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ServiceStandard",
                table: "yjcar",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CommunicateDays",
                table: "xjuser",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MaintainDays",
                table: "xjuser",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Typenum",
                table: "xjuser",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ServiceStandard",
                table: "yjcar");

            migrationBuilder.DropColumn(
                name: "CommunicateDays",
                table: "xjuser");

            migrationBuilder.DropColumn(
                name: "MaintainDays",
                table: "xjuser");

            migrationBuilder.DropColumn(
                name: "Typenum",
                table: "xjuser");
        }
    }
}
