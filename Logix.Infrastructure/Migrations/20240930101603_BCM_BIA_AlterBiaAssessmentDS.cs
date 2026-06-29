using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_BIA_AlterBiaAssessmentDS : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BIAStatesId",
                table: "BCM_BIA_Assessments");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "BIAStatesId",
                table: "BCM_BIA_Assessments",
                type: "bigint",
                nullable: true);
        }
    }
}
