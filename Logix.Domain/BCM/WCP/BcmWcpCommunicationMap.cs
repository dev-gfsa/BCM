using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.WCP
{
    [Table("BCM_WCP_CommunicationMaps")]
    public partial class BcmWcpCommunicationMap
    {
        [Key]
        public long Id { get; set; }

        public long AudianceTypeId { get; set; }

        public string? Category { get; set; }

        public string? Subject { get; set; }
        public DateTime? DateUpdate { get; set; }

        [Column("Concer&Question")]
        public string? ConcerQuestion { get; set; }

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
