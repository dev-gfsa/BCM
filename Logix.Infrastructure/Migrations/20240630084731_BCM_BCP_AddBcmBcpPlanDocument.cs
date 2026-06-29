using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_BCP_AddBcmBcpPlanDocument : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_BCP_PlanDocuments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BcmBcpPlanId = table.Column<long>(type: "bigint", nullable: true),
                    BcmDocumentId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_BCP_PlanDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_BCP_PlanDocuments_BCM_BCP_Plans_BcmBcpPlanId",
                        column: x => x.BcmBcpPlanId,
                        principalTable: "BCM_BCP_Plans",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BCP_PlanDocuments_BCM_Documents_BcmDocumentId",
                        column: x => x.BcmDocumentId,
                        principalTable: "BCM_Documents",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_PlanDocuments_BcmBcpPlanId",
                table: "BCM_BCP_PlanDocuments",
                column: "BcmBcpPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_PlanDocuments_BcmDocumentId",
                table: "BCM_BCP_PlanDocuments",
                column: "BcmDocumentId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_BCP_PlanDocuments");
        }
    }
}
