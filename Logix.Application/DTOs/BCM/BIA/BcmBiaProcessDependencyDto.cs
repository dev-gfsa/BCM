using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Pro;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BIA
{
    public class BcmBiaProcessDependencyDto //BiaProcessDependency
    {
        [CustomRequired("This is Required")]
        public long? Id { get; set; }
        public long? BcmProActivityId { get; set; }
        public long? BcmBiaAssessmentId { get; set; }

        public bool? IsDeleted { get; set; }
        public BcmProActivityDto? BcmProActivity { get; set; }
        public BcmBiaAssessmentDto? BcmBiaAssessment { get; set; }
    }

    public class BcmBiaProcessDependencyAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmProActivityId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }
    }

    public class BcmBiaProcessDependencyEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmProActivityId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }
    }

    public class BcmBiaProcessDependencyFilterDto
    {
        public long? BcmProActivityId { get; set; } = null;
        public long? BcmBiaAssessmentId { get; set; } = null;
    }
}
