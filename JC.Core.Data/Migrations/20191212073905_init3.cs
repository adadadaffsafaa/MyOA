using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaintainDay",
                table: "CostomerType",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ServiceStandard",
                table: "CostomerType",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "XJDay",
                table: "CostomerType",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaintainDay",
                table: "CostomerType");

            migrationBuilder.DropColumn(
                name: "ServiceStandard",
                table: "CostomerType");

            migrationBuilder.DropColumn(
                name: "XJDay",
                table: "CostomerType");
        }
    }
}
