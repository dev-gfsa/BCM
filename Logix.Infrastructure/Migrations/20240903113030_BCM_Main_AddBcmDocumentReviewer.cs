using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_Main_AddBcmDocumentReviewer : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_DocumentReviewers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BcmDocumentId = table.Column<long>(type: "bigint", nullable: true),
                    BcmEmployeeId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_DocumentReviewers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_DocumentReviewers_BCM_Documents_BcmDocumentId",
                        column: x => x.BcmDocumentId,
                        principalTable: "BCM_Documents",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_DocumentReviewers_BCM_Employees_BcmEmployeeId",
                        column: x => x.BcmEmployeeId,
                        principalTable: "BCM_Employees",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_DocumentReviewers_BcmDocumentId",
                table: "BCM_DocumentReviewers",
                column: "BcmDocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_DocumentReviewers_BcmEmployeeId",
                table: "BCM_DocumentReviewers",
                column: "BcmEmployeeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_DocumentReviewers");
        }
    }
}
