using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init83 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ApproveDateTime",
                table: "ServiceFeePayment",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Attached",
                table: "ServiceFeePayment",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "InstallPayment",
                type: "text",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApproveDateTime",
                table: "ServiceFeePayment");

            migrationBuilder.DropColumn(
                name: "Attached",
                table: "ServiceFeePayment");

            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "InstallPayment");
        }
    }
}
