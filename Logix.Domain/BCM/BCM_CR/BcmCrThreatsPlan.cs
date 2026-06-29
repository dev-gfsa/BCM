using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.BCM_CR
{
    [Table("BCM_CR_Threats_Plans")]
    public partial class BcmCrThreatsPlan   // BcmCrThreatsPlan
    {

        [Key]
        public long Id { get; set; }
        [Column("CRPlan_Id")]
        public long? CrplanId { get; set; }
        [Column("Threat_Id")]
        public long? ThreatId { get; set; }
        public long CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }

    }
}
