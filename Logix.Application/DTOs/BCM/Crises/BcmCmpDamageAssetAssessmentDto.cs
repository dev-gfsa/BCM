using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpDamageAssetAssessmentDto
    {

        public long? Id { get; set; }
        public string? DisruptionDescription { get; set; }

        public long? TypeDisruptionId { get; set; }
        public long? BcmLocation { get; set; }
        public string? NatureofDamage { get; set; }
        public bool? SiteSafeForContinuing { get; set; }
        public string? YesNoDescription { get; set; }
        public long? ReportPreparedBy { get; set; }
        public string? ReportDate { get; set; }
        public string? ExpectedTimeForRecovery { get; set; }
        public long? CrisesEventId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmCmpDamageAssetAssessmentAddDto
    {

        [Required]
        public string? DisruptionDescription { get; set; } 

        [Required, Range(1, Int64.MaxValue)]
        public long? BcmLocation { get; set; }

        public long? TypeDisruptionId { get; set; }
        public string? NatureofDamage { get; set; }

        public bool? SiteSafeForContinuing { get; set; }

        public string? YesNoDescription { get; set; }

        public long? ReportPreparedBy { get; set; }

        public string? ReportDate { get; set; } = null!;

        public string? ExpectedTimeForRecovery { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? CrisesEventId { get; set; }
        public List<BcmCmpDamagedAssetsDetailDto>? Details { get; set; }

    }

    public class BcmCmpDamageAssetAssessmentEditDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [Required]
        public string? DisruptionDescription { get; set; } = null!;

        [Required, Range(1, Int64.MaxValue)]
        public long? BcmLocation { get; set; }

        public long? TypeDisruptionId { get; set; }

        public string? NatureofDamage { get; set; }

        public bool? SiteSafeForContinuing { get; set; }

        public string? YesNoDescription { get; set; }

        public long? ReportPreparedBy { get; set; }

        public string? ReportDate { get; set; }

        public string? ExpectedTimeForRecovery { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? CrisesEventId { get; set; }
        public List<BcmCmpDamagedAssetsDetailDto>? Details { get; set; }

    }



    public class DamageAssetAssessmentVw
    {
        public long Id { get; set; }

        public string? DisruptionDescription { get; set; }

        public long? BcmLocation { get; set; }

        public string? Location { get; set; }

        public string? NatureofDamage { get; set; }

        public bool? SiteSafeForContinuing { get; set; }

        public string? YesNoDescription { get; set; }

        public long? ReportPreparedBy { get; set; }

        public string? ReportEmployee { get; set; }

        public string? ReportDate { get; set; }

        public string? ExpectedTimeForRecovery { get; set; }

        public long? CrisesEventId { get; set; }

        public bool? IsDeleted { get; set; }

        public long? TypeDisruptionId { get; set; }

        public string? TypeDisruption { get; set; }
        public List<BcmCmpDamagedAssetsDetailDto>? Details { get; set; }

    }

    public class BcmCmpDamageAssetAssessmentFilterDto
    {



        public string? DisruptionDescription { get; set; } = "";
        public long? BcmLocation { get; set; } = 0;
        public long? TypeDisruptionId { get; set; } = 0;
        public string? NatureofDamage { get; set; } = "";
        public bool? SiteSafeForContinuing { get; set; }
        public string? YesNoDescription { get; set; } = "";
        public long? ReportPreparedBy { get; set; } = 0;
        public string? ReportDate { get; set; } = "";
        public string? ExpectedTimeForRecovery { get; set; } = "";
        public long? CrisesEventId { get; set; } = 0;



    }
}
