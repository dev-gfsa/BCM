using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.CM;

[Keyless]
public partial class RequestDetailsVw
{
    public long Id { get; set; }

    public string? Title { get; set; }

    public string? Initiated { get; set; }

    public string? Department { get; set; }

    public string? RequestDate { get; set; }

    public string? RequestDescription { get; set; }

    public string? Reason { get; set; }

    public string? Benefit { get; set; }

    public string? Purpose { get; set; }

    public string? Alternate { get; set; }

    public string? ApprovalSate { get; set; }

    [Column("BCM_CM_ApprovalSateId")]
    public long? BcmCmApprovalSateId { get; set; }

    [Column("Color_Status")]
    public string? ColorStatus { get; set; }

    public long? RequestChangeType { get; set; }

    [StringLength(200)]
    public string? EstimatedTime { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? EstimatedCost { get; set; }

    public string? Risks { get; set; }

    public string? ImpactIfNotImplemented { get; set; }

    public string? ResourceRequired { get; set; }

    [StringLength(255)]
    public string? ApprovalStateJustification { get; set; }

    public string? Reviewed { get; set; }

    public string? Approved { get; set; }

    public string? SkillRequirement { get; set; }
    public bool? IsDeleted { get; set; }
}
