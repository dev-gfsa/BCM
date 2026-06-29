using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BIA
{
    public class BcmBiaLocationDependencyDto //BiaLocationDependency
    {
        [CustomRequired("This is Required")]
        public long? Id { get; set; }
        public long? BcmLocationId { get; set; }
        public long? BcmBiaAssessmentId { get; set; }

        public bool? IsDeleted { get; set; }
        public BcmLocationDto? BcmLocation { get; set; }
        public BcmBiaAssessmentDto? BcmBiaAssessment { get; set; }
    }

    public class BcmBiaLocationDependencyAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmLocationId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }
    }

    public class BcmBiaLocationDependencyEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmLocationId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }
    }

    public class BcmBiaLocationDependencyFilterDto
    {
        public long? BcmLocationId { get; set; } = null;
        public long? BcmBiaAssessmentId { get; set; } = null;
    }
}
