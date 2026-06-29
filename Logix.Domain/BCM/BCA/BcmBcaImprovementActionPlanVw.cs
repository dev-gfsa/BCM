using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCA
{
    [Keyless]
    public partial class BcmBcaImprovementActionPlanVw
    {
        public long Id { get; set; }

        public string? ImprovementPlanName { get; set; }

        public bool? IsDeleted { get; set; }

        public long? ActionPlanDepartment { get; set; }

        public string? DepartmentName { get; set; }

        public string? DepartmentDescription { get; set; }

        public long? ResponsibleForUpdation { get; set; }

        public string? EmployeeName { get; set; }

        public string? EmployeeDescription { get; set; }

        public string? EmployeeEmail { get; set; }

        public string? EmployeeMobile { get; set; }

        public string? EmployeeAddress { get; set; }

        public long EeventCriseId { get; set; }

        public string? CrisesName { get; set; }

        public string? CrisesDescription { get; set; }
    }

}
