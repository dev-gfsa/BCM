using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_AddBcmVendorVendorServicing : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_VendorVendorServicings",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BcmVendorId = table.Column<long>(type: "bigint", nullable: true),
                    BcmVendorServicingId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_VendorVendorServicings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_VendorVendorServicings_BCM_Vendors_BcmVendorId",
                        column: x => x.BcmVendorId,
                        principalTable: "BCM_Vendors",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_VendorVendorServicings_BCM_VendorServicings_BcmVendorServicingId",
                        column: x => x.BcmVendorServicingId,
                        principalTable: "BCM_VendorServicings",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_VendorVendorServicings_BcmVendorId",
                table: "BCM_VendorVendorServicings",
                column: "BcmVendorId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_VendorVendorServicings_BcmVendorServicingId",
                table: "BCM_VendorVendorServicings",
                column: "BcmVendorServicingId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_VendorVendorServicings");
        }
    }
}
