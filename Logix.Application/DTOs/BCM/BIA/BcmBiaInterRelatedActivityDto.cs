using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Pro;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BIA
{
    public class BcmBiaInterRelatedActivityDto //BiaInterRelatedActivity
    {
        [CustomRequired("This is Required")]
        public long? Id { get; set; }
        public string? Name { get; set; }
        public string? Normal { get; set; }
        public string? Restart { get; set; }
        public string? Remark { get; set; }
        public long? BcmProActivityId { get; set; }
        public long? BcmBiaAssessmentId { get; set; }

        public bool? IsDeleted { get; set; }
        public BcmProActivityDto? BcmProActivity { get; set; }
        public BcmBiaAssessmentDto? BcmBiaAssessment { get; set; }
    }

    public class BcmBiaInterRelatedActivityAddDto
    {
        public long? Id { get; private set; }
        public string? Name { get; set; }
        public string? Normal { get; set; }
        public string? Restart { get; set; }

        [CustomRequired("This is Required")]
        public string? Remark { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmProActivityId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }
    }

    public class BcmBiaInterRelatedActivityEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Normal { get; set; }
        public string? Restart { get; set; }

        [CustomRequired("This is Required")]
        public string? Remark { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmProActivityId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }
    }

    public class BcmBiaInterRelatedActivityFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Normal { get; set; } = string.Empty;
        public string? Restart { get; set; } = string.Empty;
        public string? Remark { get; set; } = string.Empty;
        public long? BcmProActivityId { get; set; } = null;
        public long? BcmBiaAssessmentId { get; set; } = null;
    }
}
