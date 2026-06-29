using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCP
{
    [Keyless]
    public partial class BcmBcpRecoveryActivityStepsVw
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? TimeFrame { get; set; }

        public int? Status { get; set; }

        public string? MetricForSuccess { get; set; }

        public string? ResourceRequired { get; set; }

        public string? StartDate { get; set; }

        public string? EndDate { get; set; }

        public long? BcmVendorId { get; set; }

        public string? VendorName { get; set; }

        public long? BcmEmployeeId { get; set; }

        public string? EmployeeName { get; set; }

        public long? BcmBcpRecoveryActivityId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
