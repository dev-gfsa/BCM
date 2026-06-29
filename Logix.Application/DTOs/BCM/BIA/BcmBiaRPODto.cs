using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BIA
{
    public class BcmBiaRPODto //BiaRPO
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? TimeIndicators { get; set; }
        public string? Details { get; set; }
        public int? Answer { get; set; }
        public long? BcmBiaAssessmentId { get; set; }

        public bool? IsDeleted { get; set; } = false;
        public BcmBiaAssessmentDto? BcmBiaAssessment { get; set; }
    }

    public class BcmBiaRPOAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? TimeIndicators { get; set; }
        public string? Details { get; set; }

        [CustomRequired("This is Required")]
        public int? Answer { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }
    }

    public class BcmBiaRPOEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? TimeIndicators { get; set; }
        public string? Details { get; set; }

        [CustomRequired("This is Required")]
        public int? Answer { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }
    }

    public class BcmBiaRPOFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public string? TimeIndicators { get; set; } = string.Empty;
        public string? Details { get; set; } = string.Empty;
        public int? Answer { get; set; } = null;
        public long? BcmBiaAssessmentId { get; set; } = null;
    }
}
