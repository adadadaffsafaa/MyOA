using Microsoft.EntityFrameworkCore.Migrations;

namespace JC.Core.Data.Migrations
{
    public partial class init80 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CommunicationExperience",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Contacts",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactsTelephone",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaintenanceExperience",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MattersNeedingAttention",
                table: "CKSIMInfo",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SiteRequirements",
                table: "CKSIMInfo",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CommunicationExperience",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "Contacts",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "ContactsTelephone",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "MaintenanceExperience",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "MattersNeedingAttention",
                table: "CKSIMInfo");

            migrationBuilder.DropColumn(
                name: "SiteRequirements",
                table: "CKSIMInfo");
        }
    }
}
