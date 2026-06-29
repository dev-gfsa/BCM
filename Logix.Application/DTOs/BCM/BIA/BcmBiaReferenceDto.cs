using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BIA
{
    public class BcmBiaReferenceDto //BiaReference
    {
        [CustomRequired("This is Required")]
        public long? Id { get; set; }
        public string? Name { get; set; }
        public string? Remark { get; set; }
        public string? URL { get; set; }
        public long? BcmDocumentId { get; set; }
        public long? BcmBiaAssessmentId { get; set; }

        public bool? IsDeleted { get; set; }
        public BcmDocumentDto? BcmDocument { get; set; }
        public BcmBiaAssessmentDto? BcmBiaAssessment { get; set; }
    }

    public class BcmBiaReferenceAddDto
    {
        public long? Id { get; private set; }
        public string? Name { get; set; }
        public string? Remark { get; set; }
        public string? URL { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmDocumentId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }
    }

    public class BcmBiaReferenceEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Remark { get; set; }
        public string? URL { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmDocumentId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }
    }

    public class BcmBiaReferenceFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Remark { get; set; } = string.Empty;
        public string? URL { get; set; } = string.Empty;
        public long? BcmDocumentId { get; set; } = null;
        public long? BcmBiaAssessmentId { get; set; } = null;
    }
}
