using Logix.Domain.BCM.Crises;

namespace Logix.API.Controllers.BCMReports.CMPReport.ViewModel
{
	public class BCMDamageAssessment
	{
		public BcmCmpDamageAssetAssessmentVw? DamageAssetAssessment { get; set; }
		public List<BcmCmpDamagedAssetsDetailVw?> DamagedAssetsDetailVws { get; set; }
	}
}
