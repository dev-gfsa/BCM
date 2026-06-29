using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_BIA_Schema : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
               name: "BCM_BIA_Authors",
               schema: "UBcmm",
               newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "BCM_BIA_Reviewers",
                schema: "UBcmm",
                newSchema: "dbo");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "BCM_BIA_Reviewers",
                schema: "dbo");

            migrationBuilder.RenameTable(
                name: "BCM_BIA_Authors",
                schema: "dbo");
        }
    }
}
