using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.IAP
{
    [Keyless]
    public partial class BcmIapAuditPlanDepartmentVw
    {
        public long Id { get; set; }

        public long? DepartmentId { get; set; }

        public string? DepName { get; set; }

        public string? DepDescription { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
