using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_BIA_AddBusinessFunctionOptionListToBcmBiaBFOptionDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "OptionListId",
                table: "BCM_BIA_BFOptionDetails",
                type: "bigint",
                nullable: true);

            migrationBuilder.InsertData(
                table: "BCM_LookupCategories",
                columns: new[] { "Id", "CreatedBy", "Description", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name", "System" },
                values: new object[] { 26L, 1L, "Business Function Option", false, null, null, "Business Function Option", 1L });

            migrationBuilder.InsertData(
                table: "BCM_LookupData",
                columns: new[] { "BcmLookupCategoryId", "CreatedBy", "Description", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name" },
                values: new object[,]
                {
                    {26L, 1L, "No", true, false, null, null, "No" },
                    {26L, 1L, "Yes", true, false, null, null, "Yes" },
                    {26L, 1L, "Partial", true, false, null, null, "Partial" },
                    {26L, 1L, "Complete", true, false, null, null, "Complete" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_BFOptionDetails_OptionListId",
                table: "BCM_BIA_BFOptionDetails",
                column: "OptionListId");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_BIA_BFOptionDetails_BCM_LookupData_OptionListId",
                table: "BCM_BIA_BFOptionDetails",
                column: "OptionListId",
                principalTable: "BCM_LookupData",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BCM_BIA_BFOptionDetails_BCM_LookupData_OptionListId",
                table: "BCM_BIA_BFOptionDetails");

            migrationBuilder.DropIndex(
                name: "IX_BCM_BIA_BFOptionDetails_OptionListId",
                table: "BCM_BIA_BFOptionDetails");

            migrationBuilder.DeleteData(
                table: "BCM_LookupCategories",
                keyColumn: "Id",
                keyValue: 26L);

            migrationBuilder.DropColumn(
                name: "OptionListId",
                table: "BCM_BIA_BFOptionDetails");
        }
    }
}
