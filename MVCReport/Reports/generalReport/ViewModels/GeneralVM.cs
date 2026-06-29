
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace MVCReport.Reports.generalReport.ViewModels
{
	public class GeneralVM
	{
		public string ImpactName { get; set; }
		public Dictionary<string, object> Likelihoods { get; set; } = new Dictionary<string, object>();
	}

	public class RatingVM
	{
		public BcmRiskRatingDto riskRating { get; set; }
	}

	public class GeneralAfterVM
	{
		public string ImpactName { get; set; }
		public Dictionary<string, object> Likelihoods { get; set; } = new Dictionary<string, object>();
	}
	public class RiskSummaryVM
	{
		public string RatingName { get; set; }  // اسم التقييم (Extreme, High, Medium, Low)
		public int Initial { get; set; }        // القيم الأولية
		public int AfterActions { get; set; }   // القيم بعد الإجراءات
		public int RatingChange { get; set; }   // التغيير في التقييم
		public string Color { get; set; }       // اللون المرتبط بالتقييم
	}
	public class RiskInfoVM
	{
		public int rowCounts { get; set; }
		public decimal totalRiskExposures { get; set; }
		public int totalTreatments { get; set; }
		public long totalProgressPercentages { get; set; }
	}
}
