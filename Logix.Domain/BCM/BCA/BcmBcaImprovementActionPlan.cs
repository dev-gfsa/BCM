using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCA
{
    [Table("BCM_BCA_ImprovementActionPlan")]
    public partial class BcmBcaImprovementActionPlan
    {
        [Key]
        public long Id { get; set; }

        public long? ActionPlanDepartment { get; set; }

        public long? ResponsibleForUpdation { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }

        [Unicode(false)]
        public string? ImprovementPlanName { get; set; }

        public long? EeventCriseId { get; set; }
    }

}
