using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.BIA
{
    [Table("BCM_BIA_Impacts")]
    public partial class BcmBiaImpact : BaseTraceEntity //BiaImpact 
    {
        public string? Name { get; set; }

        public long? BcmBiaImpactCriteriaId { get; set; } //BcmBiaImpactCriteria
        public long? BcmBiaImpactPeriodId { get; set; } //BcmBiaImpactPeriod
        public long? BcmBiaPeriodImpactId { get; set; } //BcmBiaPeriodImpact
        public long? BcmBiaAssessmentId { get; set; } //BcmBiaAssessment

        public virtual BcmBiaImpactCriteria? BcmBiaImpactCriteria { get; set; }
        public virtual BcmBiaImpactPeriod? BcmBiaImpactPeriod { get; set; }
        public virtual BcmBiaPeriodImpact? BcmBiaPeriodImpact { get; set; }
        public virtual BcmBiaAssessment? BcmBiaAssessment { get; set; }
    }
}
