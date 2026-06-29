using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.WCP

{
    [Table("BCM_WCP_RecordsDocs")]
    public partial class BcmWcpRecordsDoc
    {
        [Key]
        public long Id { get; set; }

        public string Name { get; set; } = null!;

        public string? RetentionTime { get; set; }

        [Column("RecordLocationURL")]
        public string? RecordLocationUrl { get; set; }

        public string? DisposalMode { get; set; }

        public long? AuthorityForDisposalId { get; set; }

        public long? ResponsibleTeam { get; set; }

        [Column("WCPlanId")]
        public long WcplanId { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
