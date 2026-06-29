using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.CR
{
    public class BcmCrThreatsRiskAssessmentDto
    {
        public long Id { get; set; }
        public long ImpactId { get; set; }
        public long LikelyhoodId { get; set; }
        public long ScenarioId { get; set; }
        public long ThreatId { get; set; }
        public bool IsDeleted { get; set; }

    }

    public class BcmCrThreatsRiskAssessmentAddDto
    {

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]

        public long ImpactId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long LikelyhoodId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long ScenarioId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long ThreatId { get; set; }

    }

    public class BcmCrThreatsRiskAssessmentEditDto
    {

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]

        public long ImpactId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long LikelyhoodId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]

        public long ScenarioId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]

        public long ThreatId { get; set; }



    }

    public class BcmCrThreatsRiskAssessmentFilterDto
    {
        public long ImpactId { get; set; }
        public long LikelyhoodId { get; set; }
        public long ScenarioId { get; set; }
        public long ThreatId { get; set; }



    }


}
