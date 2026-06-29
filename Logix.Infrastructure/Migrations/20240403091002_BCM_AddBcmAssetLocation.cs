using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_AddBcmAssetLocation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_AssetLocations",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BcmAssetId = table.Column<long>(type: "bigint", nullable: true),
                    BcmLocationId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_AssetLocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_AssetLocations_BCM_Assets_BcmAssetId",
                        column: x => x.BcmAssetId,
                        principalTable: "BCM_Assets",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_AssetLocations_BCM_Locations_BcmLocationId",
                        column: x => x.BcmLocationId,
                        principalTable: "BCM_Locations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_AssetLocations_BcmAssetId",
                table: "BCM_AssetLocations",
                column: "BcmAssetId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_AssetLocations_BcmLocationId",
                table: "BCM_AssetLocations",
                column: "BcmLocationId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_AssetLocations");
        }
    }
}
