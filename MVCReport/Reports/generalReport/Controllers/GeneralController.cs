using Logix.Application.Interfaces.IServices.BCM;
using Logix.Domain.BCM.Risk;
using Microsoft.AspNetCore.Mvc;
using MVCReport.Reports.FRP.ViewModels;
using MVCReport.Reports.generalReport.DevReports;
using MVCReport.Reports.generalReport.ViewModels;

namespace MVCReport.Reports.generalReport.Controllers
{
	public class GeneralController : Controller
	{
		private readonly IBcmRiskServiceManager _bcmRiskService;

		public GeneralController(IBcmRiskServiceManager bcmRiskServiceManager)
		{
			_bcmRiskService = bcmRiskServiceManager;
		}

		[HttpGet]
		public async Task<IActionResult> Index()
		{
			// جلب البيانات من الخدمات المنفصلة
			var riskCount = await _bcmRiskService.BcmRiskService.GetAll();
			var sumExposure = await _bcmRiskService.BcmRiskAssessmentService.GetAll();
			var totalTreatmentAndProgressPercentage = await _bcmRiskService.BcmRiskTreatmentService.GetAll();

			// حساب القيم المطلوبة
			var rowCount = riskCount?.Data?.Count() ?? 0; // عدد الصفوف في Risk
			var totalRiskExposure = sumExposure?.Data?.Sum(x => x.RiskExposure) ?? 0; // مجموع RiskExposure
			var totalTreatment = totalTreatmentAndProgressPercentage?.Data?.Count() ?? 0; // عدد الصفوف في RiskTreatment
			var totalProgressPercentage = totalTreatmentAndProgressPercentage?.Data?.Any() == true ? totalTreatmentAndProgressPercentage.Data.Average(x => x.Progress) : 0; // النسبة الإجمالية للتقدم
			var riskInfoVM = new RiskInfoVM()
			{
				rowCounts= rowCount,
				totalRiskExposures= totalRiskExposure,
				totalTreatments= totalTreatment,
				totalProgressPercentages= (long)totalProgressPercentage

			};
			var resultInitial = await _bcmRiskService.BcmRiskService.GetRiskAssessmentMatrixInitial();
			var resultAfter = await _bcmRiskService.BcmRiskMatrixService.GetRiskAssessmentMatrixAfter();
			var resultSummary = await _bcmRiskService.BcmRiskMatrixService.GetRiskRiskSummery();
			var riskRatingsResult = await _bcmRiskService.BcmRiskRatingService.GetAll();

			if (resultInitial?.Data == null || resultAfter?.Data == null || riskRatingsResult?.Data == null || resultSummary?.Data == null)
			{
				return BadRequest("No data found");
			}

			var riskMatrixListInitial = ParseRiskData(resultInitial.Data);
			var riskMatrixListAfter = ParseRiskDataAfter(resultAfter.Data); // استخدام دالة جديدة لتحويل البيانات إلى GeneralAfterVM
			var riskMatrSummary = ParseRiskDataSummary(resultSummary.Data);
			var riskRatingList = riskRatingsResult.Data.Select(r => new RatingVM { riskRating = r }).ToList();
			var bcmRiskMatrixData = await _bcmRiskService.BcmRiskMatrixService.GetAllVW();

			if (bcmRiskMatrixData?.Data == null)
			{
				return BadRequest("No data found");
			}

			// تحويل البيانات إلى List<BcmRiskMatrixVw> إذا لزم الأمر
			var bcmRiskMatrixList = ParseBcmRiskMatrixData(bcmRiskMatrixData.Data);
			GeneralReport generalReport = new GeneralReport(riskMatrixListInitial, riskMatrixListAfter, riskRatingList, riskMatrSummary, riskInfoVM, bcmRiskMatrixList);
			ViewData["Report"] = generalReport;
			return View("~/Views/_ReportViewer.cshtml");
		}

		private List<GeneralVM> ParseRiskData(dynamic data)
		{
			var riskMatrixList = new List<GeneralVM>();

			foreach (var item in data)
			{
				var dict = (IDictionary<string, object>)item;

				var viewModel = new GeneralVM
				{
					ImpactName = dict.ContainsKey("ImpactName") ? dict["ImpactName"]?.ToString() : "",
					Likelihoods = dict
						.Where(kvp => kvp.Key != "ImpactName")
						.ToDictionary(kvp => kvp.Key, kvp => kvp.Value ?? "0")
				};

				riskMatrixList.Add(viewModel);
			}

			return riskMatrixList;
		}

		private List<GeneralAfterVM> ParseRiskDataAfter(dynamic data)
		{
			var riskMatrixList = new List<GeneralAfterVM>();

			foreach (var item in data)
			{
				var dict = (IDictionary<string, object>)item;

				var viewModel = new GeneralAfterVM
				{
					ImpactName = dict.ContainsKey("ImpactName") ? dict["ImpactName"]?.ToString() : "",
					Likelihoods = dict
						.Where(kvp => kvp.Key != "ImpactName")
						.ToDictionary(kvp => kvp.Key, kvp => kvp.Value ?? "0")
				};

				riskMatrixList.Add(viewModel);
			}

			return riskMatrixList;
		}

		private List<RiskSummaryVM> ParseRiskDataSummary(dynamic data)
		{
			var riskSummary = new List<RiskSummaryVM>();

			foreach (var item in data)
			{
				var dict = (IDictionary<string, object>)item;

				var viewModel = new RiskSummaryVM
				{
					RatingName = dict.ContainsKey("RatingName") ? dict["RatingName"]?.ToString() : "",
					Initial = dict.ContainsKey("Initial") ? Convert.ToInt32(dict["Initial"]) : 0,
					AfterActions = dict.ContainsKey("AfterActions") ? Convert.ToInt32(dict["AfterActions"]) : 0,
					RatingChange = dict.ContainsKey("RatingChange") ? Convert.ToInt32(dict["RatingChange"]) : 0,
					Color = dict.ContainsKey("Color") ? dict["Color"]?.ToString() : ""
				};

				riskSummary.Add(viewModel);
			}

			return riskSummary;
		}


		private List<BcmRiskMatrixVw> ParseBcmRiskMatrixData(IEnumerable<BcmRiskMatrixVw> data)
		{
			var bcmRiskMatrixList = new List<BcmRiskMatrixVw>();

			foreach (var item in data)
			{
				var viewModel = new BcmRiskMatrixVw
				{
					Risksid = item.Risksid ?? 0, // استخدام القيمة الافتراضية إذا كانت null
					LikelyhoodIntial = item.LikelyhoodIntial ?? 0,
					ImpactIntial = item.ImpactIntial ?? 0,
					LikelyHoodAfter = item.LikelyHoodAfter ?? 0,
					ImpactAfter = item.ImpactAfter ?? 0,
					RiskType = item.RiskType ?? "",
					Context = item.Context ?? ""
				};

				bcmRiskMatrixList.Add(viewModel);
			}

			return bcmRiskMatrixList;
		}
	}
}