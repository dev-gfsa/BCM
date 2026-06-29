using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Framework;
using Logix.Domain.BCM.Main;
using Logix.Domain.BCM.Pro;

namespace Logix.Domain.BCM.BIA
{
    [Table("BCM_BIA_Assessments")]
    public partial class BcmBiaAssessment : BaseTraceEntity //BiaAssessment 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? AssessmentDate { get; set; }
        public string? LastReviewDate { get; set; }
        public string? NextReview { get; set; }

        public long? ProcessClassificationId { get; set; }
        public long? BIAStateId { get; set; }
        public long? BIAClassId { get; set; }
        public long? BIACategoryId { get; set; }
        public long? BcmEmployeeId { get; set; } //Employee
        public long? BcmDepartmentId { get; set; } //Department
        public long? BcmProActivityId { get; set; } //Activity

        public virtual BcmLookupData? ProcessClassification { get; set; }
        public virtual BcmLookupData? BIAState { get; set; }
        public virtual BcmLookupData? BIAClass { get; set; }
        public virtual BcmLookupData? BIACategory { get; set; }
        public virtual BcmEmployee? BcmEmployee { get; set; }
        public virtual BcmDepartment? BcmDepartment { get; set; }
        public virtual BcmProActivity? BcmProActivity { get; set; }
    }
}
