using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init75 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CKSimEquipment",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CameraAccessories",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RegularAccessories",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StorageAccessories",
                table: "CKSIMInfo",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CKSimEquipment",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "CameraAccessories",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "RegularAccessories",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "StorageAccessories",
                table: "CKSIMInfo");
        }
    }
}
