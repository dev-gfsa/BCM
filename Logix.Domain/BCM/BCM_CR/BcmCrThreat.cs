using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.BCM_CR
{
    [Table("BCM_CR_Threats")]
    public partial class BcmCrThreat : BaseTraceEntity
    {
       

        [StringLength(255)]
        public string? Name { get; set; }

        [StringLength(255)]
        public string? Description { get; set; }

        [Column("BCMCRClassId")]
        public long? BcmcrclassId { get; set; }

        [Column("BCM_CR_Crisis_Response_Plan_Id")]
        public long? BcmCrCrisisResponsePlanId { get; set; }

        [Column("Impact_Id")]
        public long? ImpactId { get; set; }

        [Column("Probability_Id")]
        public long? ProbabilityId { get; set; }
    }
}
