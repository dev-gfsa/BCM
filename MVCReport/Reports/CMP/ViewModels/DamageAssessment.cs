using Logix.Domain.BCM.Crises;

namespace MVCReport.Reports.CMP.ViewModels
{
    public class DamageAssessment
    {
        public BcmCmpDamageAssetAssessmentVw? DamageAssetAssessment { get; set; }
        public List<BcmCmpDamagedAssetsDetailVw?> DamagedAssetsDetailVws { get; set; }
    }
}
