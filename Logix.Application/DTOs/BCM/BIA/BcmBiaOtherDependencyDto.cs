using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BIA
{
    public class BcmBiaOtherDependencyDto //BiaOtherDependency
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Type { get; set; }
        public long? BcmBiaAssessmentId { get; set; }
        public long? CategoryId { get; set; }

        public bool? IsDeleted { get; set; } = false;
        public BcmBiaAssessmentDto? BcmBiaAssessment { get; set; }
        public BcmLookupDataDto? Category { get; set; }
    }

    public class BcmBiaOtherDependencyAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        [CustomRequired("This is Required")]
        public int? Type { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? CategoryId { get; set; }
    }

    public class BcmBiaOtherDependencyEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        [CustomRequired("This is Required")]
        public int? Type { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? CategoryId { get; set; }
    }

    public class BcmBiaOtherDependencyFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public int? Type { get; set; } = null;
        public long? BcmBiaAssessmentId { get; set; } = null;
        public long? CategoryId { get; set; } = null;
    }
}
