using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init144 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CarType",
                table: "Install",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CarType",
                table: "FinanceOtherTask",
                maxLength: 36,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CarType",
                table: "Install");

            migrationBuilder.DropColumn(
                name: "CarType",
                table: "FinanceOtherTask");
        }
    }
}
