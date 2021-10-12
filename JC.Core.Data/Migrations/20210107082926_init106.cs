using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init106 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastTimePayDate",
                type: "datetime",
                table: "ServiceFeeBatchPayment",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextTimePayDate",
                type: "datetime",
                table: "ServiceFeeBatchPayment",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentMode",
                table: "ServiceFeeBatchPayment",
                maxLength: 36,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastTimePayDate",
                table: "ServiceFeeBatchPayment");

            migrationBuilder.DropColumn(
                name: "NextTimePayDate",
                table: "ServiceFeeBatchPayment");

            migrationBuilder.DropColumn(
                name: "PaymentMode",
                table: "ServiceFeeBatchPayment");
        }
    }
}
