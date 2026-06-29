using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BIA
{
    public class BcmBiaMMRDto //BiaMMR
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? TimeRequired { get; set; }
        public string? Remark { get; set; }
        public int? Type { get; set; }
        public long? TimeLineId { get; set; }
        public long? BcmBiaAssessmentId { get; set; }

        public bool? IsDeleted { get; set; } = false;
        public BcmBiaAssessmentDto? BcmBiaAssessment { get; set; }
        public BcmLookupDataDto? TimeLine { get; set; }
    }

    public class BcmBiaMMRAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        [CustomRequired("This is Required")]
        public string? TimeRequired { get; set; }
        public string? Remark { get; set; }

        [CustomRequired("This is Required")]
        public int? Type { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? TimeLineId { get; set; }
    }

    public class BcmBiaMMRAddFromBiaAssessmentDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }
    }

    public class BcmBiaMMREditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        //[CustomRequired("This is Required")]
        public string? TimeRequired { get; set; }
        public string? Remark { get; set; }

        [CustomRequired("This is Required")]
        public int? Type { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? TimeLineId { get; set; }
    }

    public class BcmBiaMMRFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public string? TimeRequired { get; set; } = string.Empty;
        public string? Remark { get; set; } = string.Empty;
        public int? Type { get; set; } = null;
        public long? BcmBiaAssessmentId { get; set; } = null;
        public long? TimeLineId { get; set; } = null;
    }
}
