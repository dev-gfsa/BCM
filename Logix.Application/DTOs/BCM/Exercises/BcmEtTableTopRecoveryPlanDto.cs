using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtTableTopRecoveryPlanDto
    {
        public long? Id { get; set; }

        public long? ItDrPlanId { get; set; }
        public string? EvaluationNote { get; set; }

        public string? Mtpd { get; set; }

        public string? Mtpdjustification { get; set; }

        public string? Rto { get; set; }

        public string? Rtojustification { get; set; }

        public string? Attribute { get; set; }

        public string? Rpojustification { get; set; }
        public long? TopTestMethodId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmEtTableTopRecoveryPlanEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long? Id { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? ItDrPlanId { get; set; }
        [Required]
        public string? EvaluationNote { get; set; } = null!;
        [Required]
        public string? Mtpd { get; set; } = null!;

        public string? Mtpdjustification { get; set; }

        [Required]
        public string? Rto { get; set; } = null!;

        public string? Rtojustification { get; set; }
        [Required]
        public string? Attribute { get; set; } = null!;

        public string? Rpojustification { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? TopTestMethodId { get; set; }
    }

    public class BcmEtTableTopRecoveryPlanAddDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long? ItDrPlanId { get; set; }
        [Required]
        public string? EvaluationNote { get; set; } = null!;
        [Required]
        public string? Mtpd { get; set; } = null!;

        public string? Mtpdjustification { get; set; }

        [Required]
        public string? Rto { get; set; } = null!;

        public string? Rtojustification { get; set; }
        [Required]
        public string? Attribute { get; set; } = null!;

        public string? Rpojustification { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? TopTestMethodId { get; set; }

    }

    public class BcmEtTableTopRecoveryPlanFilterDto
    {

        public long? ItDrPlanId { get; set; } = 0;
        public string? EvaluationNote { get; set; } = "";

        public string? Mtpd { get; set; } = "";

        public string? Mtpdjustification { get; set; } = "";

        public string? Rto { get; set; } = "";

        public string? Rtojustification { get; set; } = "";

        public string? Attribute { get; set; } = "";

        public string? Rpojustification { get; set; } = "";
        public long? TopTestMethodId { get; set; } = 0;

    }
}
