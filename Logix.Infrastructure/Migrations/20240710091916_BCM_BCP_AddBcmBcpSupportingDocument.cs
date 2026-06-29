using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_BCP_AddBcmBcpSupportingDocument : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_BCP_SupportingDocuments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BcmDocumentId = table.Column<long>(type: "bigint", nullable: true),
                    BcmBcpRecoveryActivityStepId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_BCP_SupportingDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_BCP_SupportingDocuments_BCM_BCP_RecoveryActivitySteps_BcmBcpRecoveryActivityStepId",
                        column: x => x.BcmBcpRecoveryActivityStepId,
                        principalTable: "BCM_BCP_RecoveryActivitySteps",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BCP_SupportingDocuments_BCM_Documents_BcmDocumentId",
                        column: x => x.BcmDocumentId,
                        principalTable: "BCM_Documents",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_SupportingDocuments_BcmBcpRecoveryActivityStepId",
                table: "BCM_BCP_SupportingDocuments",
                column: "BcmBcpRecoveryActivityStepId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_SupportingDocuments_BcmDocumentId",
                table: "BCM_BCP_SupportingDocuments",
                column: "BcmDocumentId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_BCP_SupportingDocuments");
        }
    }
}
