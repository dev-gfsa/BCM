using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.IAP
{
    [Table("BCM_IAP_Audit_Training_Attend")]
    public partial class BcmIapAuditTrainingAttendDto
    {
        public long Id { get; set; }

        public long? AuditorId { get; set; }

        public string? TrainingDuration { get; set; }

        public string? TrainingDate { get; set; }

        public string? TrainingAgency { get; set; }

        public bool? IsDeleted { get; set; }
    }
    public partial class BcmIapAuditTrainingAttendEditDto
    {
        public long Id { get; set; }

        public long? AuditorId { get; set; }

        public string? TrainingDuration { get; set; }

        public string? TrainingDate { get; set; }

        public string? TrainingAgency { get; set; }

    }
    public partial class BcmIapAuditTrainingAttendFilterDto
    {
        public long Id { get; set; }

        public long? AuditorId { get; set; }

        public string? TrainingDuration { get; set; }

        public string? TrainingDate { get; set; }

        public string? TrainingAgency { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
