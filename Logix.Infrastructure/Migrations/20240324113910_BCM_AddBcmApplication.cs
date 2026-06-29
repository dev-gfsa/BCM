using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_AddBcmApplication : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_Applications",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Version = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RTO = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BusinessImpact = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ParentId = table.Column<long>(type: "bigint", nullable: true),
                    BcmDepartmentId = table.Column<long>(type: "bigint", nullable: true),
                    BcmContactId = table.Column<long>(type: "bigint", nullable: true),
                    BcmVendorId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_Applications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_Applications_BCM_Applications_ParentId",
                        column: x => x.ParentId,
                        principalTable: "BCM_Applications",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_Applications_BCM_Contacts_BcmContactId",
                        column: x => x.BcmContactId,
                        principalTable: "BCM_Contacts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_Applications_BCM_Departments_BcmDepartmentId",
                        column: x => x.BcmDepartmentId,
                        principalTable: "BCM_Departments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_Applications_BCM_Vendors_BcmVendorId",
                        column: x => x.BcmVendorId,
                        principalTable: "BCM_Vendors",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_Applications_BcmContactId",
                table: "BCM_Applications",
                column: "BcmContactId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_Applications_BcmDepartmentId",
                table: "BCM_Applications",
                column: "BcmDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_Applications_BcmVendorId",
                table: "BCM_Applications",
                column: "BcmVendorId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_Applications_ParentId",
                table: "BCM_Applications",
                column: "ParentId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_Applications");
        }
    }
}
