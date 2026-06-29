using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Crises
{
    [Table("BCM_CMP_WarningandCommunicatio_Plans")]
    public partial class BcmCmpWarningandCommunicatioPlan
    {
        [Key]
        public long Id { get; set; }
        [Column("WCPanId")]
        public long? WcpanId { get; set; }
        [Column("BcmCMPlanId")]
        public long? BcmCmplanId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
