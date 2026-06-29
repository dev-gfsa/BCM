using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Framework;
using Logix.Domain.BCM.Main;

namespace Logix.Domain.BCM.BCP
{
    [Table("BCM_BCP_Plans")]
    public partial class BcmBcpPlan : BaseTraceEntity //BcmBcpPlan 
    {
        public string? Name { get; set; }
        public string? Overview { get; set; }
        public string? Scope { get; set; }
        public string? Policy { get; set; }
        public string? Objective { get; set; }
        public string? ApprovalDate { get; set; }
        public string? NextReviewDate { get; set; }
        public string? Template { get; set; }

        public long? BcmDepartmentId { get; set; } //BcmDepartment
        public long? BcmEmployeeId { get; set; } //BcmEmployee
        public long? ApprovalStateId { get; set; } //ApprovalState
        public long? BCPLeadId { get; set; } //BCPLead

        public virtual BcmDepartment? BcmDepartment { get; set; }
        public virtual BcmEmployee? BcmEmployee { get; set; }
        public virtual BcmLookupData? ApprovalState { get; set; }
        public virtual BcmEmployee? BCPLead { get; set; }
    }
}
