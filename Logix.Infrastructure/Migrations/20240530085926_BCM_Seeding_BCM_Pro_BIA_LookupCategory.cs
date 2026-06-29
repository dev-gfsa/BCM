using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_Seeding_BCM_Pro_BIA_LookupCategory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BCM_LookupCategories",
                columns: new[] { "Id", "CreatedBy", "Description", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name", "System" },
                values: new object[] { 22L, 1L, "Activity Classification", false, null, null, "Activity Classification", 1L });

            migrationBuilder.InsertData(
                table: "BCM_LookupCategories",
                columns: new[] { "Id", "CreatedBy", "Description", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name", "System" },
                values: new object[] { 23L, 1L, "Assessment Classification", false, null, null, "Assessment Classification", 1L });

            migrationBuilder.InsertData(
                table: "BCM_LookupCategories",
                columns: new[] { "Id", "CreatedBy", "Description", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name", "System" },
                values: new object[] { 24L, 1L, "Stage for Requirement", false, null, null, "Stage for Requirement", 1L });

            migrationBuilder.InsertData(
                table: "BCM_LookupData",
                columns: new[] { "BcmLookupCategoryId", "CreatedBy", "Description", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name" },
                values: new object[,]
                {
                    {22L, 1L, "Normal", true, false, null, null, "Normal" },
                    {22L, 1L, "important", true, false, null, null, "important" },
                    {22L, 1L, "Critical", true, false, null, null, "Critical" },
                    {23L, 1L, "Normal", true, false, null, null, "Normal" },
                    {23L, 1L, "important", true, false, null, null, "important" },
                    {23L, 1L, "Critical", true, false, null, null, "Critical" },
                    {24L, 1L, "While re-starting", true, false, null, null, "While re-starting" },
                    {24L, 1L, "Normal", true, false, null, null, "Normal" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BCM_LookupCategories",
                keyColumn: "Id",
                keyValue: 22L);

            migrationBuilder.DeleteData(
                table: "BCM_LookupCategories",
                keyColumn: "Id",
                keyValue: 23L);

            migrationBuilder.DeleteData(
                table: "BCM_LookupCategories",
                keyColumn: "Id",
                keyValue: 24L);
        }
    }
}
