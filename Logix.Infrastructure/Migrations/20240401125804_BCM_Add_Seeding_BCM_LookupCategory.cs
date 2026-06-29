using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_Add_Seeding_BCM_LookupCategory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BCM_LookupCategories",
                columns: new[] { "Id", "CreatedBy", "Description", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name", "System" },
                values: new object[,]
                {
                    { 1L, 1L, "Countries", false, null, null, "Countries", 1L },
                    { 2L, 1L, "Location Types", false, null, null, "Location Types", 1L },
                    { 3L, 1L, "Document Types", false, null, null, "Document Types", 1L },
                    { 4L, 1L, "Process Activity Classification", false, null, null, "Process Activity Classification", 1L }
                });

            migrationBuilder.InsertData(
                table: "BCM_LookupData",
                columns: new[] { "Id", "BcmLookupCategoryId", "CreatedBy", "Description", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name" },
                values: new object[,]
                {
                    { 1L, 1L, 1L, "Saudi Arabia", true, false, null, null, "Saudi Arabia" },
                    { 2L, 1L, 1L, "United Arab Emirates", true, false, null, null, "United Arab Emirates" },
                    { 3L, 1L, 1L, "Kuwait", true, false, null, null, "Kuwait" },
                    { 4L, 1L, 1L, "Qatar", true, false, null, null, "Qatar" },
                    { 5L, 1L, 1L, "Bahrain", true, false, null, null, "Bahrain" },
                    { 6L, 1L, 1L, "Egypt", true, false, null, null, "Egypt" },
                    { 7L, 1L, 1L, "Yemen", true, false, null, null, "Yemen" },
                    { 8L, 2L, 1L, "Main", true, false, null, null, "Main" },
                    { 9L, 2L, 1L, "Recover", true, false, null, null, "Recover" },
                    { 10L, 3L, 1L, "Schedule", true, false, null, null, "Schedule" },
                    { 11L, 3L, 1L, "Contract", true, false, null, null, "Contract" },
                    { 12L, 3L, 1L, "Inventory", true, false, null, null, "Inventory" },
                    { 13L, 4L, 1L, "Normal", true, false, null, null, "Normal" },
                    { 14L, 4L, 1L, "important", true, false, null, null, "important" },
                    { 15L, 4L, 1L, "Critical", true, false, null, null, "Critical" }
                });

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
