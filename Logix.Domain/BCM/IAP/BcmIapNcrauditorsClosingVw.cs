using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.IAP
{
    [Keyless]
    public partial class BcmIapNcrauditorsClosingVw
    {
        public long Id { get; set; }

        public long? CorrectiveActionId { get; set; }

        public long? AuditorId { get; set; }

        public bool? IsDeleted { get; set; }

        public string? EmployeeName { get; set; }

        public string? EmployeeDescription { get; set; }

        public string? EmployeeEmail { get; set; }

        public string? EmployeeMobile { get; set; }

        public string? EmployeeAddress { get; set; }
    }

}
