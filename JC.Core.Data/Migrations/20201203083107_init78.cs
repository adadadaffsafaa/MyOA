using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init78 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CKSimEquipmentNumber",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CameraAccessoriesNumber",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PlatformName",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RegularAccessoriesNumber",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StorageAccessoriesNumber",
                table: "CKSIMInfo",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CKSimEquipmentNumber",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "CameraAccessoriesNumber",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "PlatformName",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "RegularAccessoriesNumber",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "StorageAccessoriesNumber",
                table: "CKSIMInfo");
        }
    }
}
