using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.BCA
{
    public partial class BcmBcaCorrectiveActionsReposrtDetialDto
    {
        public long Id { get; set; }

        [Column("CAPRId")]
        public long? Caprid { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ReviewActionTakenDate { get; set; }
        public string? StringReviewActionTakenDate { get; set; }

        public string? ImmediateCorrectionApplied { get; set; }

        public string? RootCause { get; set; }

        public string? CorrectiveAction { get; set; } = null!;

        [Column(TypeName = "datetime")]
        public DateTime? CorrectiveActionDate { get; set; }
        public string? StringCorrectiveActionDate { get; set; }

        public long? ActionIsEffective { get; set; }

        public string? Remarks { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcaCorrectiveActionsReposrtDetialEditDto
    {
        public long Id { get; set; }

        [Column("CAPRId")]
        public long? Caprid { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ReviewActionTakenDate { get; set; }
        public string? StringReviewActionTakenDate { get; set; }

        public string? ImmediateCorrectionApplied { get; set; }

        public string? RootCause { get; set; }

        public string? CorrectiveAction { get; set; } = null!;

        [Column(TypeName = "datetime")]
        public DateTime? CorrectiveActionDate { get; set; }
        public string? StringCorrectiveActionDate { get; set; }

        public long? ActionIsEffective { get; set; }

        public string? Remarks { get; set; }
    }
    public partial class BcmBcaCorrectiveActionsReposrtDetialFilterDto
    {
        public long Id { get; set; }

        [Column("CAPRId")]
        public long? Caprid { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ReviewActionTakenDate { get; set; }
        public string? StringReviewActionTakenDate { get; set; }

        public string? ImmediateCorrectionApplied { get; set; }

        public string? RootCause { get; set; }

        public string? CorrectiveAction { get; set; } = null!;

        [Column(TypeName = "datetime")]
        public DateTime? CorrectiveActionDate { get; set; }
        public string? StringCorrectiveActionDate { get; set; }

        public long? ActionIsEffective { get; set; }

        public string? Remarks { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
