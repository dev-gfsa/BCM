using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCA
{
    [Keyless]
    public partial class BcmBcaImprovementActionPlanDetailsVw
    {
        public long Id { get; set; }

        public long? ImprovementActionPlanId { get; set; }
        public string? ImprovementPlanName { get; set; }

        public string? ActionDescription { get; set; }

        [Column("RESPONSIBLE")]
        public long? Responsible { get; set; }

        public string? EmployeeName { get; set; }

        public string? EmployeeDescription { get; set; }

        public string? EmployeeEmail { get; set; }

        public string? EmployeeMobile { get; set; }

        public string? EmployeeAddress { get; set; }

        public DateTime? PlanedStartDate { get; set; }

        public DateTime? PlanedEndDate { get; set; }

        public DateTime? ActualStartDate { get; set; }

        public DateTime? ActualEndDate { get; set; }

        [Column("STATUS")]
        public long? Status { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
