using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCA
{
    public partial class BcmBcaCorrectiveActionProgressReportDto
    {
        public long Id { get; set; }

        public long? ImprovementActionPlanId { get; set; }

        [Column("CAPRIDate", TypeName = "datetime")]
        public DateTime? Capridate { get; set; }

        public string? DetailOfNonConformance { get; set; }

        public long? AreaofNonConformance { get; set; }
        public bool? IsDeleted { get; set; }
    }


    public partial class BcmBcaCorrectiveActionProgressReportEditDto
    {
        public long Id { get; set; }

        public long? ImprovementActionPlanId { get; set; }

        [Column("CAPRIDate", TypeName = "datetime")]
        public DateTime? Capridate { get; set; }

        public string? DetailOfNonConformance { get; set; }

        public long? AreaofNonConformance { get; set; }
    }
    public partial class BcmBcaCorrectiveActionProgressReportFilterDto
    {
        public long? Id { get; set; }

        public long? ImprovementActionPlanId { get; set; }

        public string? DetailOfNonConformance { get; set; }

        public long? AreaofNonConformance { get; set; }
        public bool? IsDeleted { get; set; }

    }


}
