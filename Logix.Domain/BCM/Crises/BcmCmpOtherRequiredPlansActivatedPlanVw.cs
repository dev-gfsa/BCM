using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpOtherRequiredPlansActivatedPlanVw
    {
        public long Id { get; set; }
        public string? Typename { get; set; }
        public long? PlanType { get; set; }
        public long? PlanId { get; set; }
        [Column("Plan_name")]
        [StringLength(250)]
        public string PlanName { get; set; } = null!;
        public long? BcmPlanId { get; set; }
        [Column("BCPId")]
        public long? Bcpid { get; set; }
        public string? Name { get; set; }
        public string? Overview { get; set; }
        public string? Scope { get; set; }
        public string? Policy { get; set; }
        public string? Objective { get; set; }
        public string? ApprovalDate { get; set; }
        public string? NextReviewDate { get; set; }
        public string? Template { get; set; }
        public long? BcmDepartmentId { get; set; }
        [Column("depart_name")]
        public string? DepartName { get; set; }
        [Column("Emp_name")]
        public string? EmpName { get; set; }
        public long? BcmEmployeeId { get; set; }
        public long? ApprovalStateId { get; set; }
        [Column("approval")]
        public string? Approval { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
