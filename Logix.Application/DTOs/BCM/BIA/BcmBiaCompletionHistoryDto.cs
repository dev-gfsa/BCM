using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BIA
{
    public class BcmBiaCompletionHistoryDto //BiaCompletionHistory
    {
        [CustomRequired("This is Required")]
        public long? Id { get; set; }
        public string? Name { get; set; }
        public string? Date { get; set; }
        public string? Signature { get; set; }
        public string? Remark { get; set; }
        public long? BcmEmployeeId { get; set; }
        public long? BcmBiaAssessmentId { get; set; }

        public bool? IsDeleted { get; set; }
        public BcmEmployeeDto? BcmEmployee { get; set; }
        public BcmBiaAssessmentDto? BcmBiaAssessment { get; set; }
    }

    public class BcmBiaCompletionHistoryAddDto
    {
        public long? Id { get; private set; }
        public string? Name { get; set; }

        [CustomRequired("This is Required")]
        public string? Date { get; set; }
        public string? Signature { get; set; }
        public string? Remark { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmEmployeeId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }
    }

    public class BcmBiaCompletionHistoryEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        public string? Name { get; set; }

        [CustomRequired("This is Required")]
        public string? Date { get; set; }
        public string? Signature { get; set; }
        public string? Remark { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmEmployeeId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }
    }

    public class BcmBiaCompletionHistoryFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Date { get; set; } = string.Empty;
        public string? Signature { get; set; } = string.Empty;
        public string? Remark { get; set; } = string.Empty;
        public long? BcmEmployeeId { get; set; } = null;
        public long? BcmBiaAssessmentId { get; set; } = null;
    }
}
