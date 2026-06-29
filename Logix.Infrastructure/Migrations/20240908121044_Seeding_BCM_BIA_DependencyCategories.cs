using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class Seeding_BCM_BIA_DependencyCategories : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BCM_LookupCategories",
                columns: new[] { "Id", "CreatedBy", "Description", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name", "System" },
                values: new object[] { 31L, 1L, "Dependency Categories", false, null, null, "Dependency Categories", 1L });

            migrationBuilder.InsertData(
                table: "BCM_LookupData",
                columns: new[] { "BcmLookupCategoryId", "CreatedBy", "Description", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name" },
                values: new object[] { 31L, 1L, "Application", true, false, null, null, "Application" });

            migrationBuilder.InsertData(
                table: "BCM_LookupData",
                columns: new[] { "BcmLookupCategoryId", "CreatedBy", "Description", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name" },
                values: new object[] { 31L, 1L, "Vendor", true, false, null, null, "Vendor" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BCM_LookupCategories",
                keyColumn: "Id",
                keyValue: 31L);
        }
    }
}
