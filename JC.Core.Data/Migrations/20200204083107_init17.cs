using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init17 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "AbnormalDuration",
                table: "CarAbnormal",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TimeUnit",
                table: "CarAbnormal",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TimeUnit",
                table: "CarAbnormal");

            migrationBuilder.AlterColumn<string>(
                name: "AbnormalDuration",
                table: "CarAbnormal",
                nullable: true,
                oldClrType: typeof(int));
        }
    }
}
