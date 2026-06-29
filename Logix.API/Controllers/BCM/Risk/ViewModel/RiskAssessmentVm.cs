using Logix.Application.DTOs.BCM.Risk;

namespace Logix.API.Controllers.BCM.Risk.ViewModel
{
	public class RiskAssessmentVm
	{
		public BcmRiskAssessmentDto Assesments { get; set; }
		public BcmRiskMitigationDto Mitigations { get; set; }
	}
}
