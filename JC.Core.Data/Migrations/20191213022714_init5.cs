using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init5 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LoginName",
                table: "xjuser",
                newName: "CostomerTypeName");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CostomerTypeName",
                table: "xjuser",
                newName: "LoginName");
        }
    }
}
