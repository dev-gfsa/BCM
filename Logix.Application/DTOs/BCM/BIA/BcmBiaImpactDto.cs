using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BIA
{
    public class BcmBiaImpactDto //BiaImpact
    {
      
        public long? Id { get; set; }
        public string? Name { get; set; }
        public long? BcmBiaImpactCriteriaId { get; set; }
        public long? BcmBiaImpactPeriodId { get; set; }
        public long? BcmBiaPeriodImpactId { get; set; }
        public long? BcmBiaAssessmentId { get; set; }

        public bool? IsDeleted { get; set; }
        public BcmBiaImpactCriteriaDto? BcmBiaImpactCriteria { get; set; }
        public BcmBiaImpactPeriodDto? BcmBiaImpactPeriod { get; set; }
        public BcmBiaPeriodImpactDto? BcmBiaPeriodImpact { get; set; }
        public BcmBiaAssessmentDto? BcmBiaAssessment { get; set; }
    }

    public class DisruptionImpact //DisruptionImpact
    {
       
        public long? Id { get; set; }
        public string? Name { get; set; }

        public List<BcmBiaImpactDto>? BcmBiaImpact {  get; set; }


    }


    public class BcmBiaImpactAddDto
    {
        public long? Id { get; private set; }
        public string? Name { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaPeriodImpactId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaImpactPeriodId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaImpactCriteriaId { get; set; }
    }

    public class BcmBiaImpactEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        public string? Name { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaPeriodImpactId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaImpactPeriodId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaImpactCriteriaId { get; set; }
    }

    public class BcmBiaImpactFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public long? BcmBiaPeriodImpactId { get; set; } = null;
        public long? BcmBiaAssessmentId { get; set; } = null;
        public long? BcmBiaImpactCriteriaId { get; set; } = null;
        public long? BcmBiaImpactPeriodId { get; set; } = null;
    }
}
