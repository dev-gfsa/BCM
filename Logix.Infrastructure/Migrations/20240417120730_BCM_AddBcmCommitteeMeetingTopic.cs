using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_AddBcmCommitteeMeetingTopic : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_CommitteeMeetingTopics",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateAndTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BcmCommitteeMeetingAgendaId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_CommitteeMeetingTopics", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_CommitteeMeetingTopics_BCM_CommitteeMeetingAgendas_BcmCommitteeMeetingAgendaId",
                        column: x => x.BcmCommitteeMeetingAgendaId,
                        principalTable: "BCM_CommitteeMeetingAgendas",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_CommitteeMeetingTopics_BcmCommitteeMeetingAgendaId",
                table: "BCM_CommitteeMeetingTopics",
                column: "BcmCommitteeMeetingAgendaId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_CommitteeMeetingTopics");
        }
    }
}
