using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.IAP
{
    [Keyless]
    public partial class BcmIapInternalauditorsVw
    {
        public long Id { get; set; }

        public bool? IsDeleted { get; set; }

        public long? AuditorId { get; set; }

        public string? EmployeeName { get; set; }

        public string? EmployeeDescription { get; set; }

        public string? EmployeeEmail { get; set; }

        public string? EmployeeMobile { get; set; }

        public string? EmployeeAddress { get; set; }

        public long? Dep { get; set; }

        public string? DepartmentName { get; set; }

        public string? DepartmentDescription { get; set; }

        public long? Designation { get; set; }
        public string? PositionName { get; set; }

        public string? PositionDescription { get; set; }

    }

}
