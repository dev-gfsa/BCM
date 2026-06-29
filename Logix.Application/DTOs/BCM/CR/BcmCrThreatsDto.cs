using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.CR
{
    public class BcmCrThreatDto
    {

        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }

        public string? Description { get; set; }


        public long? BcmcrclassId { get; set; }


        [Column("Threats_Scenario_Id")]
        public long? BcmCrCrisisResponsePlanId { get; set; }

        [Column("Impact_Id")]
        public long? ImpactId { get; set; }

        [Column("Probability_Id")]
        public long? ProbabilityId { get; set; }

        public bool IsDeleted { get; set; }
    }

    public class BcmCrThreatAddDto
    {
        [CustomRequired("This is Required")]

        public string? Name { get; set; }

        public string? Description { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmcrclassId { get; set; }

        public long? BcmCrCrisisResponsePlanId { get; set; }

        [Column("Impact_Id")]
        public long? ImpactId { get; set; }

        [Column("Probability_Id")]
        public long? ProbabilityId { get; set; }
    }


    public class BcmCrThreatEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }


        public string? Description { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]

        public long? BcmcrclassId { get; set; }

        public long? BcmCrCrisisResponsePlanId { get; set; }

        [Column("Impact_Id")]
        public long? ImpactId { get; set; }

        [Column("Probability_Id")]
        public long? ProbabilityId { get; set; }
    }

    public class BcmCrThreatFilterDto
    {


        public string? Name { get; set; } = "";

        public string? Description { get; set; } = "";

        public long? BcmcrclassId { get; set; } = 0;

        public long? BcmCrCrisisResponsePlanId { get; set; }=0;
    }


}