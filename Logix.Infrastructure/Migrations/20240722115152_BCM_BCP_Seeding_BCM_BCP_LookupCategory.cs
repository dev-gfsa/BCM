using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_BCP_Seeding_BCM_BCP_LookupCategory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BCM_LookupCategories",
                columns: new[] { "Id", "CreatedBy", "Description", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name", "System" },
                values: new object[] { 25L, 1L, "Approval State", false, null, null, "Approval State", 1L });

            migrationBuilder.InsertData(
                table: "BCM_LookupData",
                columns: new[] { "BcmLookupCategoryId", "CreatedBy", "Description", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name" },
                values: new object[] { 25L, 1L, "Draft", true, false, null, null, "Draft" });

            migrationBuilder.InsertData(
                table: "BCM_LookupData",
                columns: new[] { "BcmLookupCategoryId", "CreatedBy", "Description", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name" },
                values: new object[] { 25L, 1L, "Under Review", true, false, null, null, "Under Review" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BCM_LookupCategories",
                keyColumn: "Id",
                keyValue: 25L);
        }
    }
}
