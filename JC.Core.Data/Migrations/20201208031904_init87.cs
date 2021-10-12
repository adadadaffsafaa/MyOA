using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init87 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CameraAccessoriesID",
                table: "Install",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EquipmentID",
                table: "Install",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RegularAccessoriesID",
                table: "Install",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StorageAccessoriesID",
                table: "Install",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CameraAccessoriesID",
                table: "Install");

            migrationBuilder.DropColumn(
                name: "EquipmentID",
                table: "Install");

            migrationBuilder.DropColumn(
                name: "RegularAccessoriesID",
                table: "Install");

            migrationBuilder.DropColumn(
                name: "StorageAccessoriesID",
                table: "Install");
        }
    }
}
