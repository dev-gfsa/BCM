using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCA
{
    [Keyless]
    public partial class BcmBcaImprovementActionPlanPrepareVw
    {
        public long Id { get; set; }

        public long? ImprovementActionPlanId { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? PrepareDate { get; set; }

        public long? ResponsibleforUpdationId { get; set; }

        public long? DesignationId { get; set; }

        public bool? IsDeleted { get; set; }

        public string? DepartmentName { get; set; }

        public string? DepartmentDescription { get; set; }

        public string? EmployeeName { get; set; }

        public string? EmployeeDescription { get; set; }

        public string? Email { get; set; }

        public string? Mobile { get; set; }

        public string? Address { get; set; }
    }

}
