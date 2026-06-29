using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_AddBcmCommitteeMeetingResolution : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_CommitteeMeetingResolutions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BcmCommitteeMeetingTopicId = table.Column<long>(type: "bigint", nullable: true),
                    BcmCommitteeMeetingId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_CommitteeMeetingResolutions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_CommitteeMeetingResolutions_BCM_CommitteeMeetings_BcmCommitteeMeetingId",
                        column: x => x.BcmCommitteeMeetingId,
                        principalTable: "BCM_CommitteeMeetings",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_CommitteeMeetingResolutions_BCM_CommitteeMeetingTopics_BcmCommitteeMeetingTopicId",
                        column: x => x.BcmCommitteeMeetingTopicId,
                        principalTable: "BCM_CommitteeMeetingTopics",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_CommitteeMeetingResolutions_BcmCommitteeMeetingId",
                table: "BCM_CommitteeMeetingResolutions",
                column: "BcmCommitteeMeetingId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_CommitteeMeetingResolutions_BcmCommitteeMeetingTopicId",
                table: "BCM_CommitteeMeetingResolutions",
                column: "BcmCommitteeMeetingTopicId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_CommitteeMeetingResolutions");
        }
    }
}
