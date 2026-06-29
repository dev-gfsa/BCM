using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_BCP_AddBcmBcpPlanLocation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_BCP_PlanLocations",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BcmBcpPlanId = table.Column<long>(type: "bigint", nullable: true),
                    BcmLocationId = table.Column<long>(type: "bigint", nullable: true),
                    LocationTypeId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_BCP_PlanLocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_BCP_PlanLocations_BCM_BCP_Plans_BcmBcpPlanId",
                        column: x => x.BcmBcpPlanId,
                        principalTable: "BCM_BCP_Plans",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BCP_PlanLocations_BCM_Locations_BcmLocationId",
                        column: x => x.BcmLocationId,
                        principalTable: "BCM_Locations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BCP_PlanLocations_BCM_LookupData_LocationTypeId",
                        column: x => x.LocationTypeId,
                        principalTable: "BCM_LookupData",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_PlanLocations_BcmBcpPlanId",
                table: "BCM_BCP_PlanLocations",
                column: "BcmBcpPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_PlanLocations_BcmLocationId",
                table: "BCM_BCP_PlanLocations",
                column: "BcmLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_PlanLocations_LocationTypeId",
                table: "BCM_BCP_PlanLocations",
                column: "LocationTypeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_BCP_PlanLocations");
        }
    }
}
