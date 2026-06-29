using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.CM
{
    public class BcmCmChangeExecutionRecordDto
    {
        public long Id { get; set; }
        public string? ExecutedChanges { get; set; }

        public string? EffectiveDate { get; set; }
        public long? VerifiedBy { get; set; }

        public string? VerificationDate { get; set; }
        public long? RequestStagId { get; set; }
        public string? StageChangJustification { get; set; }
        public long? ChgRequestId { get; set; }

        public bool IsDeleted { get; set; }
    }

    public class BcmCmChangeExecutionRecordAddDto
    {
        public long? Id { get; set; }
        public string? ExecutedChanges { get; set; }
        [StringLength(10)]
        public string? EffectiveDate { get; set; }
        public long? VerifiedBy { get; set; }
        [StringLength(10)]
        public string? VerificationDate { get; set; }
        public long? RequestStagId { get; set; }
        public string? StageChangJustification { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? ChgRequestId { get; set; }


    }

    public class BcmCmChangeExecutionRecordEditDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        public string? ExecutedChanges { get; set; }
        [StringLength(10)]
        public string? EffectiveDate { get; set; }
        public long? VerifiedBy { get; set; }
        [StringLength(10)]
        public string? VerificationDate { get; set; }
        public long? RequestStagId { get; set; }
        public string? StageChangJustification { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? ChgRequestId { get; set; }


    }

    public class BcmCmChangeExecutionRecordFilterDto
    {

        public string? ExecutedChanges { get; set; } = "";
        public string? EffectiveDate { get; set; } = "";
        public long? VerifiedBy { get; set; } = 0;

        public string? VerificationDate { get; set; } = "";
        public long? RequestStagId { get; set; } = 0;
        public string? StageChangJustification { get; set; } = "";
        public long? ChgRequestId { get; set; } = 0;


    }
}
