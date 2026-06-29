using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpDamageAssetAssessmentVw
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
    }
}
