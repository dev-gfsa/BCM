using Logix.API.Controllers.BCM.Risk;
using Logix.API.Controllers.BCMReports.BIAReport.DevReport;
using Logix.API.Controllers.BCMReports.BIAReport.ViewModel;
using Logix.API.Controllers.BCMReports.RiskGenaritReport.DevReport;
using Logix.API.Controllers.BCMReports.RiskGenaritReport.ViewModel;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Domain.BCM.Risk;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Logix.API.Controllers.BCMReports.RiskGenaritReport.Controller
{
	public class BCMRiskGeneralController : BaseRiskApiController
	{
		private readonly IBcmRiskServiceManager _bcmRiskService;

		public BCMRiskGeneralController(IBcmRiskServiceManager bcmRiskServiceManager)
		{
			_bcmRiskService = bcmRiskServiceManager;
		}

		[HttpGet("Index")]
		public async Task<IActionResult> Index()
		{
			try { 
			// جلب البيانات من الخدمات المنفصلة
			var riskCount = await _bcmRiskService.BcmRiskService.GetAll();
			var sumExposure = await _bcmRiskService.BcmRiskAssessmentService.GetAll();
			var totalTreatmentAndProgressPercentage = await _bcmRiskService.BcmRiskTreatmentService.GetAll();

			// حساب القيم المطلوبة
			var rowCount = riskCount?.Data?.Count() ?? 0; // عدد الصفوف في Risk
			var totalRiskExposure = sumExposure?.Data?.Sum(x => x.RiskExposure) ?? 0; // مجموع RiskExposure
			var totalTreatment = totalTreatmentAndProgressPercentage?.Data?.Count() ?? 0; // عدد الصفوف في RiskTreatment
			var totalProgressPercentage = totalTreatmentAndProgressPercentage?.Data?.Any() == true ? totalTreatmentAndProgressPercentage.Data.Average(x => x.Progress) : 0; // النسبة الإجمالية للتقدم
			var riskInfoVM = new BCMRiskInfoVM()
			{
				rowCounts = rowCount,
				totalRiskExposures = totalRiskExposure,
				totalTreatments = totalTreatment,
				totalProgressPercentages = (long)totalProgressPercentage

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
			var riskRatingList = riskRatingsResult.Data.Select(r => new BCMRatingVM { riskRating = r }).ToList();
			var bcmRiskMatrixData = await _bcmRiskService.BcmRiskMatrixService.GetAllVW();

			if (bcmRiskMatrixData?.Data == null)
			{
				return BadRequest("No data found");
			}

			// تحويل البيانات إلى List<BcmRiskMatrixVw> إذا لزم الأمر
			var bcmRiskMatrixList = ParseBcmRiskMatrixData(bcmRiskMatrixData.Data);
				BCMGenralReport generalReport = new BCMGenralReport(riskMatrixListInitial, riskMatrixListAfter, riskRatingList, riskMatrSummary, riskInfoVM, bcmRiskMatrixList);
				// تحويل التقرير إلى PDF
				var reportStream = new MemoryStream();
				generalReport.ExportToPdf(reportStream);
				reportStream.Position = 0;

				// إرجاع الملف كـ PDF
				return File(reportStream, "application/pdf", $"Report_.pdf");
			}
			catch (Exception ex)
			{
				Log.Error(ex, "{Message}", ex.Message);
				return StatusCode(500, "Internal server error");
			}
		}

		private List<BCMGeneralVM> ParseRiskData(dynamic data)
		{
			var riskMatrixList = new List<BCMGeneralVM>();

			foreach (var item in data)
			{
				var dict = (IDictionary<string, object>)item;

				var viewModel = new BCMGeneralVM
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

		private List<BCMGeneralAfterVM> ParseRiskDataAfter(dynamic data)
		{
			var riskMatrixList = new List<BCMGeneralAfterVM>();

			foreach (var item in data)
			{
				var dict = (IDictionary<string, object>)item;

				var viewModel = new BCMGeneralAfterVM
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

		private List<BCMRiskSummaryVM> ParseRiskDataSummary(dynamic data)
		{
			var riskSummary = new List<BCMRiskSummaryVM>();

			foreach (var item in data)
			{
				var dict = (IDictionary<string, object>)item;

				var viewModel = new BCMRiskSummaryVM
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
