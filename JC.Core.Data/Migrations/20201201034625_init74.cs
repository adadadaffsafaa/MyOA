using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init74 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Id",
                table: "ServiceFeePayment",
                maxLength: 36,
                nullable: false,
                oldClrType: typeof(string));

            migrationBuilder.AlterColumn<string>(
                name: "Id",
                table: "InstallPayment",
                maxLength: 36,
                nullable: false,
                oldClrType: typeof(string));

            migrationBuilder.AddColumn<DateTime>(
                name: "ApproveDateTime",
                table: "InstallPayment",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Attached",
                table: "InstallPayment",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BusinessId",
                table: "Install",
                maxLength: 36,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApproveDateTime",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "Attached",
                table: "InstallPayment");

            migrationBuilder.DropColumn(
                name: "BusinessId",
                table: "Install");

            migrationBuilder.AlterColumn<string>(
                name: "Id",
                table: "ServiceFeePayment",
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "Id",
                table: "InstallPayment",
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 36);
        }
    }
}
