using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_BIA_AddBcmBiaResourcesRequired : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_BIA_ResourcesRequireds",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Normal = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Other = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BcmBiaAssessmentId = table.Column<long>(type: "bigint", nullable: true),
                    BcmApplicationId = table.Column<long>(type: "bigint", nullable: true),
                    BcmLocationId = table.Column<long>(type: "bigint", nullable: true),
                    BcmEmployeeId = table.Column<long>(type: "bigint", nullable: true),
                    BcmPositionId = table.Column<long>(type: "bigint", nullable: true),
                    BcmVendorId = table.Column<long>(type: "bigint", nullable: true),
                    BcmAssetId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_BIA_ResourcesRequireds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_BIA_ResourcesRequireds_BCM_Applications_BcmApplicationId",
                        column: x => x.BcmApplicationId,
                        principalTable: "BCM_Applications",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BIA_ResourcesRequireds_BCM_Assets_BcmAssetId",
                        column: x => x.BcmAssetId,
                        principalTable: "BCM_Assets",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BIA_ResourcesRequireds_BCM_BIA_Assessments_BcmBiaAssessmentId",
                        column: x => x.BcmBiaAssessmentId,
                        principalTable: "BCM_BIA_Assessments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BIA_ResourcesRequireds_BCM_Employees_BcmEmployeeId",
                        column: x => x.BcmEmployeeId,
                        principalTable: "BCM_Employees",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BIA_ResourcesRequireds_BCM_Locations_BcmLocationId",
                        column: x => x.BcmLocationId,
                        principalTable: "BCM_Locations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BIA_ResourcesRequireds_BCM_Positions_BcmPositionId",
                        column: x => x.BcmPositionId,
                        principalTable: "BCM_Positions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BIA_ResourcesRequireds_BCM_Vendors_BcmVendorId",
                        column: x => x.BcmVendorId,
                        principalTable: "BCM_Vendors",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_ResourcesRequireds_BcmApplicationId",
                table: "BCM_BIA_ResourcesRequireds",
                column: "BcmApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_ResourcesRequireds_BcmAssetId",
                table: "BCM_BIA_ResourcesRequireds",
                column: "BcmAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_ResourcesRequireds_BcmBiaAssessmentId",
                table: "BCM_BIA_ResourcesRequireds",
                column: "BcmBiaAssessmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_ResourcesRequireds_BcmEmployeeId",
                table: "BCM_BIA_ResourcesRequireds",
                column: "BcmEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_ResourcesRequireds_BcmLocationId",
                table: "BCM_BIA_ResourcesRequireds",
                column: "BcmLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_ResourcesRequireds_BcmPositionId",
                table: "BCM_BIA_ResourcesRequireds",
                column: "BcmPositionId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_ResourcesRequireds_BcmVendorId",
                table: "BCM_BIA_ResourcesRequireds",
                column: "BcmVendorId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_BIA_ResourcesRequireds");
        }
    }
}
