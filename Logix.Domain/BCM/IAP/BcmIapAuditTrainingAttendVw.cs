using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.IAP
{
    [Keyless]
    public partial class BcmIapAuditTrainingAttendVw
    {
        public long Id { get; set; }

        public bool? IsDeleted { get; set; }

        public long? AuditorId { get; set; }

        public string? TrainingDuration { get; set; }

        public string? TrainingDate { get; set; }

        public string? TrainingAgency { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Email { get; set; }

        public string? Mobile { get; set; }

        public string? Address { get; set; }
    }

}
