using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Application.DTOs.BCA
{
    [Table("BCM_BCA_ImprovementActionPlan")]
    public partial class BcmBcaImprovementActionPlanDto
    {
        public long Id { get; set; }

        public long? ActionPlanDepartment { get; set; }

        public long? ResponsibleForUpdation { get; set; }
        public bool? IsDeleted { get; set; }

        [Unicode(false)]
        public string? ImprovementPlanName { get; set; }

        public long? EeventCriseId { get; set; }
    }

    public partial class BcmBcaImprovementActionPlanEditDto
    {
        public long Id { get; set; }

        public long? ActionPlanDepartment { get; set; }

        public long? ResponsibleForUpdation { get; set; }

        [Unicode(false)]
        public string? ImprovementPlanName { get; set; }

        public long? EeventCriseId { get; set; }
    }
    public partial class BcmBcaImprovementActionPlanFilterDto
    {
        public long? Id { get; set; } = 0;

        public long? ActionPlanDepartment { get; set; } = 0;

        public long? ResponsibleForUpdation { get; set; } = 0;


        [Unicode(false)]
        public string? ImprovementPlanName { get; set; } = "";

        public long? EeventCriseId { get; set; } = 0;
    }


}
