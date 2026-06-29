using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.WCP
{
    [Keyless]
    public partial class BcmWcpRecordsDocsVw
    {
        public long Id { get; set; }

        public string Name { get; set; } = null!;

        public string? RetentionTime { get; set; }

        [Column("RecordLocationURL")]
        public string? RecordLocationUrl { get; set; }

        public string? DisposalMode { get; set; }

        [Column("WCPlanId")]
        public long? WcplanId { get; set; }

        public bool? IsDeleted { get; set; }

        public long? AuthorityForDisposalId { get; set; }

        public string? PositionName { get; set; }

        public long? ResponsibleTeam { get; set; }

        public string? TeamName { get; set; }
    }


}
