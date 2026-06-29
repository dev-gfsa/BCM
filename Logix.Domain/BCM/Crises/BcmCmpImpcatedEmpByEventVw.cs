using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpImpcatedEmpByEventVw
    {
        public long Id { get; set; }

        public long? EmpId { get; set; }

        public string? Description { get; set; }

        public string? EmpName { get; set; }

        public string? Mobile { get; set; }

        public string? Address { get; set; }

        public long? CrisesEventId { get; set; }

        public bool? IsDeleted { get; set; }

        public string? Email { get; set; }

        public long? BcmDepartmentId { get; set; }

        public string? Department { get; set; }
    }
}
