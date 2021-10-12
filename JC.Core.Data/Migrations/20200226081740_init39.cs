using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init39 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "MaintainDate",
                table: "MaintainData",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "MaintainDate",
                table: "CarAbnormal",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SMSData",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(nullable: false),
                    Creator = table.Column<string>(nullable: true),
                    Updater = table.Column<string>(nullable: true),
                    UpdateTime = table.Column<DateTime>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    Content = table.Column<string>(nullable: true),
                    Phone = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SMSData", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SMSData");

            migrationBuilder.DropColumn(
                name: "MaintainDate",
                table: "MaintainData");

            migrationBuilder.DropColumn(
                name: "MaintainDate",
                table: "CarAbnormal");
        }
    }
}
