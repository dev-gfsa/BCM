using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.CM
{
    public class BcmCmRequestDto
    {
        public long Id { get; set; }
        public string? Title { get; set; }
        public long? InitiatedBy { get; set; }
        public long? DepartmentBy { get; set; }
        public string? RequestDate { get; set; }
        public string? RequestDescription { get; set; }
        public string? Reason { get; set; }
        public string? Benefit { get; set; }
        public string? Purpose { get; set; }
        public string? Alternate { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class BcmCmRequestAddDto
    {
        public long? Id { get; set; }
        public string? Title { get; set; }

        [Required]
        [Range(1, Int64.MaxValue)]
        
        public long? InitiatedBy { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? DepartmentBy { get; set; }
        [Required]
        public string? RequestDate { get; set; } = null!;
        public string? RequestDescription { get; set; }
        public string? Reason { get; set; }
        public string? Benefit { get; set; }
        public string? Purpose { get; set; }
        public string? Alternate { get; set; }

        //[Required]
        //[Range(1, Int64.MaxValue)]
        public long? BcmCmStagesRequestId { get; set; }
        //[Required]
        //[Range(1, Int64.MaxValue)]
        public long? BcmCmApprovalSateId { get; set; }

    }




    public class RequestAddDto
    {
        public long? Id { get; set; }

        public long? InitiatedBy { get; set; }
        public string? Title { get; set; }
        public long? DepartmentBy { get; set; }

        public string? RequestDate { get; set; } = null!;
        public string? RequestDescription { get; set; }
        public string? Reason { get; set; }
        public string? Benefit { get; set; }
        public string? Purpose { get; set; }
        public string? Alternate { get; set; }
        public long? RequestChangeType { get; set; }

        public string? EstimatedTime { get; set; }

        public decimal? EstimatedCost { get; set; }
        public string? Risks { get; set; }
        public string? ImpactIfNotImplemented { get; set; }
        public string? ResourceRequired { get; set; }
        public string? SkillRequirement { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? BcmCmStagesRequestId { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? BcmCmApprovalSateId { get; set; }

        //public RequiredActionPlanAddDto actionPlan {  get; set; }
        public List<AffectedDocumentAddDto> bcmDocument { get; set; }

        //public List<ActionPlanDetailAddDto> bcmCmActionPlanDetail {  get; set; }

    }

    public class BcmCmRequestEditDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? InitiatedBy { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? DepartmentBy { get; set; }
        public string? Title { get; set; }
        [Required]
        public string? RequestDate { get; set; } = null!;
        public string? RequestDescription { get; set; }
        public string? Reason { get; set; }
        public string? Benefit { get; set; }
        public string? Purpose { get; set; }
        public string? Alternate { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? BcmCmStagesRequestId { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? BcmCmApprovalSateId { get; set; }


    }
    public class BcmCmApprovalSateCharts
    {
        public long? Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Color { get; set; }
        public long? Count { get; set; }
        public long? Value { get; set; }


    }

    public class BcmCmStagesRequesCharts
    {
        public long? Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Color { get; set; }
        public long? Count { get; set; }



    }
    public class BcmCmStateApproval
    {
        public string? ExecutedChanges { get; set; }
        public long StateId { get; set; }
        public long RequesId { get; set; }
        public string? StageChangJustification { get; set; }
    }



    public class BcmCmRequestFilterDto
    {

        public string Initiated { get; set; } = "";
        public string? Title { get; set; } = "";
        public string Department { get; set; } = "";
        public long? InitiatedBy { get; set; } = 0;
        public long? DepartmentBy { get; set; } = 0;
        public string? RequestDate { get; set; } = "";
        public string? RequestDescription { get; set; } = "";
        public string? Reason { get; set; } = "";
        public string? Benefit { get; set; } = "";
        public string? Purpose { get; set; } = "";
        public string? Alternate { get; set; } = "";
        public long? ApprovalSate { get; set; } = 0;
        public long? BcmCmStagesRequestId { get; set; } = 0;

        public long? BcmCmApprovalSateId { get; set; } = 0;

    }
}
