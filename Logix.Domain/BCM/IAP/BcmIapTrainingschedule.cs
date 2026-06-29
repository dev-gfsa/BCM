using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.IAP
{
    [Table("BCM_IAP_Trainingschedule")]
    public partial class BcmIapTrainingschedule
    {
        [Key]
        public long Id { get; set; }

        [Column("auditPlanId")]
        public long? AuditPlanId { get; set; }

        public string? TraningDate { get; set; }

        [Column("fromTime")]
        public string? FromTime { get; set; }

        public string? ToTime { get; set; }

        public string? Activity { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
