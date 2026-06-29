using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.CM
{
    public class BcmCmChangeRequestImpactAnalysisDto
    {

        public long Id { get; set; }
        public long? RequestChangeType { get; set; }

        public string? EstimatedTime { get; set; }

        public decimal? EstimatedCost { get; set; }
        public string? Risks { get; set; }
        public string? ImpactIfNotImplemented { get; set; }
        public string? ResourceRequired { get; set; }
        public long? ApprovalState { get; set; }

        public string? ApprovalStateJustification { get; set; }
        public long? ReviewedBy { get; set; }
        public long? ApprovedBy { get; set; }
        public long? ChgRequestId { get; set; }
        public bool IsDeleted { get; set; }
        public string? SkillRequirement { get; set; }
    }

    public class BcmCmChangeRequestImpactAnalysisAddDto
    {

        public long? Id { get; set; }
        public long? RequestChangeType { get; set; }

        public string? EstimatedTime { get; set; }

        public decimal? EstimatedCost { get; set; }
        public string? Risks { get; set; }
        public string? ImpactIfNotImplemented { get; set; }
        public string? ResourceRequired { get; set; }
        public long? ApprovalState { get; set; }

        public string? ApprovalStateJustification { get; set; }
        public long? ReviewedBy { get; set; }
        public long? ApprovedBy { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? ChgRequestId { get; set; }
        public string? SkillRequirement { get; set; }

    }



    public class ChangeRequestImpactAnalysisAddDto
    {

        public long? Id { get; set; }
        public long? RequestChangeType { get; set; }

        public string? EstimatedTime { get; set; }

        public decimal? EstimatedCost { get; set; }
        public string? Risks { get; set; }
        public string? ImpactIfNotImplemented { get; set; }
        public string? ResourceRequired { get; set; }
        public long? ChgRequestId { get; set; }
        public string? SkillRequirement { get; set; }

    }


    public class BcmCmChangeRequestImpactAnalysisEditDto
    {

        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        public long? RequestChangeType { get; set; }

        public string? EstimatedTime { get; set; }

        public decimal? EstimatedCost { get; set; }
        public string? Risks { get; set; }
        public string? ImpactIfNotImplemented { get; set; }
        public string? ResourceRequired { get; set; }
        public long? ApprovalState { get; set; }

        public string? ApprovalStateJustification { get; set; }

        public long? ReviewedBy { get; set; }
        public long? ApprovedBy { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? ChgRequestId { get; set; }
        public string? SkillRequirement { get; set; }

    }

    public class BcmCmChangeRequestImpactAnalysisFilterDto
    {


        public long? RequestChangeType { get; set; } = 0;

        public string? EstimatedTime { get; set; } = "";

        public decimal? EstimatedCost { get; set; } = 0;
        public string? Risks { get; set; } = "";
        public string? ImpactIfNotImplemented { get; set; } = "";
        public string? ResourceRequired { get; set; } = "";
        public long? ApprovalState { get; set; } = 0;

        public string? ApprovalStateJustification { get; set; } = "";
        public long? ReviewedBy { get; set; } = 0;
        public long? ApprovedBy { get; set; } = 0;
        public long? ChgRequestId { get; set; } = 0;
        public string? Reviewed { get; set; } = "";
        public string Approved { get; set; } = "";
        public string? SkillRequirement { get; set; } = "";

    }
}
