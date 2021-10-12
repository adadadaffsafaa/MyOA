using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init66 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Group",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    GroupName = table.Column<string>(maxLength: 50, nullable: false),
                    ParentGroupId = table.Column<string>(maxLength: 36, nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    Creator = table.Column<string>(maxLength: 36, nullable: true),
                    Updater = table.Column<string>(maxLength: 36, nullable: true),
                    UpdateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Group", x => x.Id);
                });

            //migrationBuilder.Sql(
            //     @"ALTER TABLE Group MODIFY COLUMN Id VARCHAR(36) NOT NULL COMMENT '组Id';
            //       ALTER TABLE Group MODIFY COLUMN GroupName VARCHAR(50) NOT NULL COMMENT '组名称';
            //       ALTER TABLE Group MODIFY COLUMN ParentGroupId VARCHAR(36) NULL COMMENT '父组Id';
            //       ALTER TABLE Group MODIFY COLUMN Description text NULL COMMENT '组描述';
            //       ALTER TABLE Group MODIFY COLUMN CreateDateTime datetime NOT NULL COMMENT '创建时间';
            //       ALTER TABLE Group MODIFY COLUMN Creator VARCHAR(36) NULL COMMENT '创建者';
            //       ALTER TABLE Group MODIFY COLUMN Updater VARCHAR(36) NULL COMMENT '更新人';
            //       ALTER TABLE Group MODIFY COLUMN UpdateTime datetime NULL COMMENT '更新时间';
            //       ALTER TABLE Group MODIFY COLUMN IsDeleted bit NOT NULL COMMENT '是否删除'");

            migrationBuilder.CreateTable(
                name: "UsersGroupRelation",
                columns: table => new
                {
                    Id = table.Column<string>(maxLength: 36, nullable: false),
                    UsersId = table.Column<string>(maxLength: 36, nullable: false),
                    GroupId = table.Column<string>(maxLength: 36, nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    Creator = table.Column<string>(maxLength: 36, nullable: true),
                    Updater = table.Column<string>(maxLength: 36, nullable: true),
                    UpdateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsersGroupRelation", x => x.Id);
                });

            //migrationBuilder.Sql(
            //     @"ALTER TABLE UsersGroupRelation MODIFY COLUMN Id VARCHAR(36) NOT NULL COMMENT '用户组Id';
            //       ALTER TABLE UsersGroupRelation MODIFY COLUMN UsersId VARCHAR(36) NOT NULL COMMENT '用户Id';
            //       ALTER TABLE UsersGroupRelation MODIFY COLUMN GroupId VARCHAR(36) NOT NULL COMMENT '组Id';
            //       ALTER TABLE Group MODIFY COLUMN CreateDateTime datetime NOT NULL COMMENT '创建时间';
            //       ALTER TABLE Group MODIFY COLUMN Creator VARCHAR(36) NULL COMMENT '创建者';
            //       ALTER TABLE Group MODIFY COLUMN Updater VARCHAR(36) NULL COMMENT '更新人';
            //       ALTER TABLE Group MODIFY COLUMN UpdateTime datetime NULL COMMENT '更新时间';
            //       ALTER TABLE Group MODIFY COLUMN IsDeleted bit NOT NULL COMMENT '是否删除'");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Group");

            migrationBuilder.DropTable(
                name: "UsersGroupRelation");
        }
    }
}
