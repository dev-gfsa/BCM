using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BIA
{
    public class BcmBiaDependencyDto //BiaDependency
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Type { get; set; }
        public long? BcmBiaAssessmentId { get; set; }

        public bool? IsDeleted { get; set; } = false;
        public BcmBiaAssessmentDto? BcmBiaAssessment { get; set; }

        public string Owner {  get; set; }
        

       
    }

    public class BcmBiaDependencyAddDto
    {
        public long? Id { get; private set; }
        public string? Name { get; set; }
        public string? Description { get; set; }

        public int? Type { get; set; }
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }
    }

    public class BcmBiaDependencyEditDto
    {
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        public string? Name { get; set; }
        public string? Description { get; set; }

        public int? Type { get; set; }

        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }
    }

    public class BcmBiaDependencyFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public int? Type { get; set; } = null;
        public long? BcmBiaAssessmentId { get; set; } = null;
    }
}
