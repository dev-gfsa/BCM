using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class Seeding_BCM_BIA_DDL : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BCM_LookupCategories",
                columns: new[] { "Id", "CreatedBy", "Description", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name", "System" },
                values: new object[] { 28L, 1L, "BIA States", false, null, null, "BIA States", 1L });

            migrationBuilder.InsertData(
                table: "BCM_LookupCategories",
                columns: new[] { "Id", "CreatedBy", "Description", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name", "System" },
                values: new object[] { 29L, 1L, "BIA Classes", false, null, null, "BIA Classes", 1L });

            migrationBuilder.InsertData(
                table: "BCM_LookupCategories",
                columns: new[] { "Id", "CreatedBy", "Description", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name", "System" },
                values: new object[] { 30L, 1L, "BIA Categories", false, null, null, "BIA Categories", 1L });

            migrationBuilder.InsertData(
                table: "BCM_LookupData",
                columns: new[] { "BcmLookupCategoryId", "CreatedBy", "Description", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name" },
                values: new object[,]
                {
                    { 28L, 1L, "Draft", true, false, null, null, "Draft" },
                    { 28L, 1L, "Approved", true, false, null, null, "Approved" },
                    { 29L, 1L, "Normal", true, false, null, null, "Normal" },
                    { 29L, 1L, "Important", true, false, null, null, "Important" },
                    { 29L, 1L, "Critical", true, false, null, null, "Critical" },
                    { 30L, 1L, "Process", true, false, null, null, "Process" },
                    { 30L, 1L, "Service", true, false, null, null, "Service" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BCM_LookupCategories",
                keyColumn: "Id",
                keyValue: 28L);

            migrationBuilder.DeleteData(
                table: "BCM_LookupCategories",
                keyColumn: "Id",
                keyValue: 29L);

            migrationBuilder.DeleteData(
                table: "BCM_LookupCategories",
                keyColumn: "Id",
                keyValue: 30L);
        }
    }
}
