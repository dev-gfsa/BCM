using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_Add_Seeding_BCM_CMP_Seeding_BCM_ET : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BCM_LookupCategories",
                columns: new[] { "Id", "CreatedBy", "Description", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name", "System" },
                values: new object[,]
                {
                    { 60L, 1L, "Crises State", false, null, null, "Crises State", 3L },
                    { 61L, 1L, "Plan Type", false, null, null, "Plan Type", 3L },
                    { 62L, 1L, "Exercises State", false, null, null, "Exercises State", 3L },
                    { 63L, 1L, "Test Frequency", false, null, null, "Test Frequency", 3L }
                });

            migrationBuilder.InsertData(
                table: "BCM_LookupData",
                columns: new[] { "BcmLookupCategoryId", "CreatedBy", "Description", "IsActive", "IsDeleted", "ModifiedBy", "ModifiedOn", "Name" },
                values: new object[,]
                {
                    {60L, 1L, "New", true, false, null, null, "New" },
                    {60L, 1L, "Active", true, false, null, null, "Active" },
                    {60L, 1L, "resolved", true, false, null, null, "resolved" },
                    {61L, 1L, "BCP", true, false, null, null, "BCP" },
                    {61L, 1L, "Function", true, false, null, null, "Function" },
                    {61L, 1L, "Reponses", true, false, null, null, "Reponses" },
                    {62L, 1L, "Pending", true, false, null, null, "Pending" },
                    {62L, 1L, "Completed", true, false, null, null, "Completed" },
                    {63L, 1L, "Half-Yearly", true, false, null, null, "Half-Yearly" },
                    {63L, 1L, "annually", true, false, null, null, "annually" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BCM_LookupCategories",
                keyColumn: "Id",
                keyValue: 60L);

            migrationBuilder.DeleteData(
                table: "BCM_LookupCategories",
                keyColumn: "Id",
                keyValue: 61L);

            migrationBuilder.DeleteData(
                table: "BCM_LookupCategories",
                keyColumn: "Id",
                keyValue: 62L);

            migrationBuilder.DeleteData(
                table: "BCM_LookupCategories",
                keyColumn: "Id",
                keyValue: 63L);
        }
    }
}
