using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCA
{
    [Keyless]
    public partial class BcmBcaCorrectiveActionProgressReportVw
    {
        public long Id { get; set; }

        public long? ImprovementActionPlanId { get; set; }

        public string? ImprovementPlanName { get; set; }

        [Column("CAPRIDate", TypeName = "datetime")]
        public DateTime? Capridate { get; set; }

        public string? DetailOfNonConformance { get; set; } = null!;

        public long? AreaofNonConformance { get; set; }

        public string? ServiceName { get; set; }

        public string? ServiceDescription { get; set; }

        public bool? IsDeleted { get; set; }
    }


}
