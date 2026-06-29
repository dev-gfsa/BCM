using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_AddBcmCommitteeMeetingMember : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_CommitteeMeetingMembers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttendanceTypeId = table.Column<long>(type: "bigint", nullable: true),
                    BcmCommitteeMeetingId = table.Column<long>(type: "bigint", nullable: true),
                    BcmEmployeeId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_CommitteeMeetingMembers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_CommitteeMeetingMembers_BCM_CommitteeMeetings_BcmCommitteeMeetingId",
                        column: x => x.BcmCommitteeMeetingId,
                        principalTable: "BCM_CommitteeMeetings",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_CommitteeMeetingMembers_BCM_Employees_BcmEmployeeId",
                        column: x => x.BcmEmployeeId,
                        principalTable: "BCM_Employees",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_CommitteeMeetingMembers_BCM_LookupData_AttendanceTypeId",
                        column: x => x.AttendanceTypeId,
                        principalTable: "BCM_LookupData",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_CommitteeMeetingMembers_AttendanceTypeId",
                table: "BCM_CommitteeMeetingMembers",
                column: "AttendanceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_CommitteeMeetingMembers_BcmCommitteeMeetingId",
                table: "BCM_CommitteeMeetingMembers",
                column: "BcmCommitteeMeetingId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_CommitteeMeetingMembers_BcmEmployeeId",
                table: "BCM_CommitteeMeetingMembers",
                column: "BcmEmployeeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_CommitteeMeetingMembers");
        }
    }
}
