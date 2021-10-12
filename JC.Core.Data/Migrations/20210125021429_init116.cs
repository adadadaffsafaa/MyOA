using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init116 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EntryBusiness",
                table: "BasicInformation",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EntryBusinessId",
                table: "BasicInformation",
                maxLength: 36,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EntryBusiness",
                table: "BasicInformation");

            migrationBuilder.DropColumn(
                name: "EntryBusinessId",
                table: "BasicInformation");
        }
    }
}
