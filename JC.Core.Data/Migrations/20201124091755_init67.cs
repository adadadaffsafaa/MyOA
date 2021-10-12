using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init67 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GroupName",
                table: "UsersGroupRelation",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UsersName",
                table: "UsersGroupRelation",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ParentGroupName",
                table: "Group",
                maxLength: 50,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GroupName",
                table: "UsersGroupRelation");

            migrationBuilder.DropColumn(
                name: "UsersName",
                table: "UsersGroupRelation");

            migrationBuilder.DropColumn(
                name: "ParentGroupName",
                table: "Group");
        }
    }
}
