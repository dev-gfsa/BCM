using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.IAP
{
    [Table("BCM_IAP_Audit_Training_Attend")]
    public partial class BcmIapAuditTrainingAttend
    {
        [Key]
        public long Id { get; set; }

        public long? AuditorId { get; set; }

        public string? TrainingDuration { get; set; }

        public string? TrainingDate { get; set; }

        public string? TrainingAgency { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
