using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_BIA_AddOptionListToBcmBiaBFCategory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "OptionListId",
                table: "BCM_BIA_BFCategories",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_BFCategories_OptionListId",
                table: "BCM_BIA_BFCategories",
                column: "OptionListId");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_BIA_BFCategories_BCM_LookupData_OptionListId",
                table: "BCM_BIA_BFCategories",
                column: "OptionListId",
                principalTable: "BCM_LookupData",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BCM_BIA_BFCategories_BCM_LookupData_OptionListId",
                table: "BCM_BIA_BFCategories");

            migrationBuilder.DropIndex(
                name: "IX_BCM_BIA_BFCategories_OptionListId",
                table: "BCM_BIA_BFCategories");

            migrationBuilder.DropColumn(
                name: "OptionListId",
                table: "BCM_BIA_BFCategories");
        }
    }
}
