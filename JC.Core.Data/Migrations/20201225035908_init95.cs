using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init95 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NumberYNAbnormal",
                table: "Install",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AmountCollected",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CollectionOrNot",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UncollectedReason",
                table: "CKSIMInfo",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NumberYNAbnormal",
                table: "Install");

            migrationBuilder.DropColumn(
                name: "AmountCollected",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "CollectionOrNot",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "UncollectedReason",
                table: "CKSIMInfo");
        }
    }
}
