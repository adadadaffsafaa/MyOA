using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init93 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CameraAccessoriesID",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RegularAccessoriesID",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StorageAccessoriesID",
                table: "CKSIMInfo",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CameraAccessoriesID",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "RegularAccessoriesID",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "StorageAccessoriesID",
                table: "CKSIMInfo");
        }
    }
}
