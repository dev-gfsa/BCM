using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Crises
{
    [Table("BCM_CMP_DamageAssetAssessment")]
    public partial class BcmCmpDamageAssetAssessment
    {

        [Key]
        public long Id { get; set; }
        public string? DisruptionDescription { get; set; }
        public long? BcmLocation { get; set; }
        public string? NatureofDamage { get; set; }
        public bool? SiteSafeForContinuing { get; set; }
        public string? YesNoDescription { get; set; }
        public long? ReportPreparedBy { get; set; }
        public string? ReportDate { get; set; }
        public string? ExpectedTimeForRecovery { get; set; }
        public long? CrisesEventId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        public long? TypeDisruptionId { get; set; }
    }
}
