using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init97 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClassField",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    Creator = table.Column<string>(maxLength: 36, nullable: true),
                    Updater = table.Column<string>(maxLength: 36, nullable: true),
                    UpdateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    ClassName = table.Column<string>(maxLength: 200, nullable: true),
                    EntityName = table.Column<string>(maxLength: 200, nullable: true),
                    EntityField = table.Column<string>(maxLength: 200, nullable: true),
                    EntityFieldDescribe = table.Column<string>(maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassField", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserClassField",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    Creator = table.Column<string>(maxLength: 36, nullable: true),
                    Updater = table.Column<string>(maxLength: 36, nullable: true),
                    UpdateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    UserId = table.Column<string>(maxLength: 36, nullable: true),
                    ClassName = table.Column<string>(maxLength: 200, nullable: true),
                    EntityField = table.Column<string>(maxLength: 200, nullable: true),
                    EntityFieldDescribe = table.Column<string>(maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserClassField", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClassField");

            migrationBuilder.DropTable(
                name: "UserClassField");
        }
    }
}
