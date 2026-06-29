using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_BIA_AddBcmBiaAssessment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_BIA_Assessments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AssessmentDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProcessClassificationId = table.Column<long>(type: "bigint", nullable: true),
                    BcmProActivityId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_BIA_Assessments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_BIA_Assessments_BCM_LookupData_ProcessClassificationId",
                        column: x => x.ProcessClassificationId,
                        principalTable: "BCM_LookupData",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BIA_Assessments_BCM_Pro_Activities_BcmProActivityId",
                        column: x => x.BcmProActivityId,
                        principalTable: "BCM_Pro_Activities",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_Assessments_BcmProActivityId",
                table: "BCM_BIA_Assessments",
                column: "BcmProActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_Assessments_ProcessClassificationId",
                table: "BCM_BIA_Assessments",
                column: "ProcessClassificationId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_BIA_Assessments");
        }
    }
}
