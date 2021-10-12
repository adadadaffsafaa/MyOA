using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init130 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RoutineTask",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    Creator = table.Column<string>(maxLength: 36, nullable: true),
                    Updater = table.Column<string>(maxLength: 36, nullable: true),
                    UpdateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    TaskType = table.Column<string>(maxLength: 36, nullable: true),
                    FinanceHandleState = table.Column<string>(maxLength: 36, nullable: true),
                    CustomerHandleState = table.Column<string>(maxLength: 36, nullable: true),
                    CostomerUnit = table.Column<string>(maxLength: 100, nullable: true),
                    CostomerName = table.Column<string>(maxLength: 100, nullable: true),
                    ContactTel = table.Column<string>(maxLength: 200, nullable: true),
                    CostomerType = table.Column<string>(maxLength: 100, nullable: true),
                    OaOperator = table.Column<string>(maxLength: 36, nullable: true),
                    Ordertime = table.Column<DateTime>(type: "datetime", nullable: false),
                    BusinessId = table.Column<string>(maxLength: 36,nullable: true),
                    Bussiness = table.Column<string>(maxLength: 36, nullable: true),
                    TaskDescribe = table.Column<string>(type: "text", nullable: true),
                    FinanceFollowSituation = table.Column<string>(type: "text", nullable: true),
                    CostomerFollowSituation = table.Column<string>(type: "text", nullable: true),
                    Enclosure = table.Column<string>(maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoutineTask", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RoutineTask");
        }
    }
}
