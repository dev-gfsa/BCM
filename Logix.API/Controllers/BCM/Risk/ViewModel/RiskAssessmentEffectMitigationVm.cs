using Logix.Application.DTOs.BCM.Risk;

namespace Logix.API.Controllers.BCM.Risk.ViewModel
{
	public class RiskAssessmentEffectMitigationVm
	{
		public BcmRiskAssessmentDto Assesments { get; set; }
		public BcmRiskEffectivnessDto Effectivness { get; set; }
		public BcmRiskMitigationDto Mitigations { get; set; }
	}
}
