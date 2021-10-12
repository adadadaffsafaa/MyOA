using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init57 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AbnormalDate",
                table: "OilAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Business",
                table: "OilAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CostomerLevel",
                table: "OilAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CostomerName",
                table: "OilAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CostomerType",
                table: "OilAbnormal",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MtorCadeInfo_ID",
                table: "OilAbnormal",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AbnormalDate",
                table: "OilAbnormal");

            migrationBuilder.DropColumn(
                name: "Business",
                table: "OilAbnormal");

            migrationBuilder.DropColumn(
                name: "CostomerLevel",
                table: "OilAbnormal");

            migrationBuilder.DropColumn(
                name: "CostomerName",
                table: "OilAbnormal");

            migrationBuilder.DropColumn(
                name: "CostomerType",
                table: "OilAbnormal");

            migrationBuilder.DropColumn(
                name: "MtorCadeInfo_ID",
                table: "OilAbnormal");
        }
    }
}
