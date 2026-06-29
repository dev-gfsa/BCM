using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_BIA_AddBcmBiaReference : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_BIA_References",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BcmDocumentId = table.Column<long>(type: "bigint", nullable: true),
                    BcmBiaAssessmentId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_BIA_References", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_BIA_References_BCM_BIA_Assessments_BcmBiaAssessmentId",
                        column: x => x.BcmBiaAssessmentId,
                        principalTable: "BCM_BIA_Assessments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BIA_References_BCM_Documents_BcmDocumentId",
                        column: x => x.BcmDocumentId,
                        principalTable: "BCM_Documents",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_References_BcmBiaAssessmentId",
                table: "BCM_BIA_References",
                column: "BcmBiaAssessmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_References_BcmDocumentId",
                table: "BCM_BIA_References",
                column: "BcmDocumentId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_BIA_References");
        }
    }
}
