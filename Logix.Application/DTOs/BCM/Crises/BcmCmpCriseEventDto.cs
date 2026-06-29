using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpCriseEventDto
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public long? Type { get; set; }
        public string? Description { get; set; }
        public long? CriseEventRootCasueId { get; set; }
        public string? StartDate { get; set; }
        public long? CrisesStateLookup { get; set; }
        public string? EndDate { get; set; }
        public string? ExpectedCrisesDuration { get; set; }
        public long? BossInVicinity { get; set; }
        public long? CrisesLocationId { get; set; }
        public long? Impact { get; set; }
        public long? Probability { get; set; }
        public long? ReportEmployeId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class CriseDetail
    {

        public BcmCmpCriseEventDto? CriseEventDto { get; set; }
        public IEnumerable<BcmCmpQualitativeAssessmentCheckListDto> QualitativeAssessmentCheckList { get; set; }
        public IEnumerable<BcmCmpDamageAssetAssessmentDto> DamageAssetAssessmen { get; set; }
    }

    public class BcmCmpCriseEventAddDto
    {
        [Required]
        public string? Name { get; set; } = null!;
        [Required, Range(1, Int64.MaxValue)]
        public long? Type { get; set; }
        public string? Description { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? CriseEventRootCasueId { get; set; }

        public string? StartDate { get; set; }

        public long? CrisesStateLookup { get; set; }

        public string? EndDate { get; set; }
        public string? ExpectedCrisesDuration { get; set; }

        public long? BossInVicinity { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? CrisesLocationId { get; set; }

        public long? Impact { get; set; }

        public long? Probability { get; set; }

        public long? ReportEmployeId { get; set; }

    }

    public class BcmCmpClassification
    {

        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Color { get; set; }
        public long Count { get; set; }



    }
    public class ImpactMatrices
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public long Value { get; set; }
        public virtual IEnumerable<ImpactsLookUp> Impacts { get; set; }


    }
    public class ImpactsLookUp
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public long Value { get; set; }
        public string Color { get; set; }
        public long Count { get; set; }
        public long LikelyHoodLookUpId { get; set; }

    }
    public class CrisesStateLookup
    {

        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Color { get; set; }
        public long Count { get; set; }



    }


    public class BcmCmpCriseEventEditDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [Required]
        public string? Name { get; set; } = null!;
        [Required, Range(1, Int64.MaxValue)]
        public long? Type { get; set; }
        public string? Description { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? CriseEventRootCasueId { get; set; }

        public string? StartDate { get; set; }

        public long? CrisesStateLookup { get; set; }

        public string? EndDate { get; set; }
        public string? ExpectedCrisesDuration { get; set; }


        public long? BossInVicinity { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? CrisesLocationId { get; set; }

        public long? Impact { get; set; }

        public long? Probability { get; set; }

        public long? ReportEmployeId { get; set; }



    }

    public class BcmCmpCriseEventFilterDto
    {





        public string? Name { get; set; } = "";
        public long? Type { get; set; } = 0;
        public string? Description { get; set; } = "";
        public long? CriseEventRootCasueId { get; set; } = 0;

        public long? CrisesStateLookup { get; set; } = 0;
        public string? StartDate { get; set; } = "";

        public string? EndDate { get; set; } = "";

        public long? BossInVicinity { get; set; } = 0;
        public long? CrisesLocationId { get; set; } = 0;


        public long? ReportEmployeId { get; set; } = 0;

        public long? Impact { get; set; } = 0;

        public long? Probability { get; set; } = 0;








    }
}
