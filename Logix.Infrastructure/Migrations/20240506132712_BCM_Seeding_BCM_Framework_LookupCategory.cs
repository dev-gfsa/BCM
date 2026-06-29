using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_Seeding_BCM_Framework_LookupCategory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BCM_LookupCategories",
                columns: new[] { "Id", "CreatedBy", "Description", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name", "System" },
                values: new object[] { 20L, 1L, "Team Types", false, null, null, "Team Types", 1L });

            migrationBuilder.InsertData(
                table: "BCM_LookupCategories",
                columns: new[] { "Id", "CreatedBy", "Description", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name", "System" },
                values: new object[] { 21L, 1L, "Resolution States", false, null, null, "Resolution States", 1L });

            migrationBuilder.InsertData(
                table: "BCM_LookupData",
                columns: new[] { "BcmLookupCategoryId", "CreatedBy", "Description", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name" },
                values: new object[,]
                {
                    { 20L, 1L, "Crisis Management", true, false, null, null, "Crisis Management" },
                    { 20L, 1L, "Disaster Recovery", true, false, null, null, "Disaster Recovery" },
                    { 21L, 1L, "Implemented", true, false, null, null, "Implemented" },
                    { 21L, 1L, "In progress", true, false, null, null, "In progress" },
                    { 21L, 1L, "Cancelled", true, false, null, null, "Cancelled" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BCM_LookupCategories",
                keyColumn: "Id",
                keyValue: 20L);

            migrationBuilder.DeleteData(
                table: "BCM_LookupCategories",
                keyColumn: "Id",
                keyValue: 21L);
        }
    }
}
