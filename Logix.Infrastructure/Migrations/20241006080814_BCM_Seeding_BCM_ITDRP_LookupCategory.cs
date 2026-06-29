using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_Seeding_BCM_ITDRP_LookupCategory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BCM_LookupCategories",
                columns: new[] { "Id", "CreatedBy", "Description", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name", "System" },
                values: new object[,]
                {
                    { 50L, 1L, "Approval State ITPlan", false, null, null, "Approval State ITPlan", 1L },
                    { 51L, 1L, "Location Types ITPlan", false, null, null, "Location Types ITPlan", 1L },
                    { 52L, 1L, "Contact Levels", false, null, null, "Contact Levels", 1L },
                    { 53L, 1L, "ActionIsEffective", false, null, null, "ActionIsEffective", 1L },
                    { 54L, 1L, "ExternalOrInternal", false, null, null, "ExternalOrInternal", 1L }
                });

            migrationBuilder.InsertData(
                table: "BCM_LookupData",
                columns: new[] { "BcmLookupCategoryId", "CreatedBy", "Description", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name" },
                values: new object[,]
                {
                    { 50L, 1L, "Approved", true, false, null, null, "Approved" },
                    { 50L, 1L, "Not approved", true, false, null, null, "Not approved" },
                    { 50L, 1L, "Pending", true, false, null, null, "Pending" },
                    { 51L, 1L, "primary", true, false, null, null, "primary" },
                    { 51L, 1L, "Alternate", true, false, null, null, "Alternate" },
                    { 54L, 1L, "Internal", true, false, null, null, "Internal" },
                    { 54L, 1L, "External", true, false, null, null, "External" },
                    { 52L, 1L, "Primary", true, false, null, null, "Primary" },
                    { 52L, 1L, "Secondary", true, false, null, null, "Secondary" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BCM_LookupCategories",
                keyColumn: "Id",
                keyValue: 53L);

            migrationBuilder.DeleteData(
                table: "BCM_LookupData",
                keyColumn: "Id",
                keyValue: 214L);

            migrationBuilder.DeleteData(
                table: "BCM_LookupData",
                keyColumn: "Id",
                keyValue: 215L);

            migrationBuilder.DeleteData(
                table: "BCM_LookupData",
                keyColumn: "Id",
                keyValue: 216L);

            migrationBuilder.DeleteData(
                table: "BCM_LookupData",
                keyColumn: "Id",
                keyValue: 217L);

            migrationBuilder.DeleteData(
                table: "BCM_LookupData",
                keyColumn: "Id",
                keyValue: 218L);

            migrationBuilder.DeleteData(
                table: "BCM_LookupData",
                keyColumn: "Id",
                keyValue: 219L);

            migrationBuilder.DeleteData(
                table: "BCM_LookupData",
                keyColumn: "Id",
                keyValue: 220L);

            migrationBuilder.DeleteData(
                table: "BCM_LookupData",
                keyColumn: "Id",
                keyValue: 221L);

            migrationBuilder.DeleteData(
                table: "BCM_LookupData",
                keyColumn: "Id",
                keyValue: 222L);

            migrationBuilder.DeleteData(
                table: "BCM_LookupCategories",
                keyColumn: "Id",
                keyValue: 50L);

            migrationBuilder.DeleteData(
                table: "BCM_LookupCategories",
                keyColumn: "Id",
                keyValue: 51L);

            migrationBuilder.DeleteData(
                table: "BCM_LookupCategories",
                keyColumn: "Id",
                keyValue: 52L);

            migrationBuilder.DeleteData(
                table: "BCM_LookupCategories",
                keyColumn: "Id",
                keyValue: 54L);
        }
    }
}
