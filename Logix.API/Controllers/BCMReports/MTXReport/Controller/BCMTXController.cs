using Logix.API.Controllers.BCM.MTX;
using Logix.API.Controllers.BCMReports.MTXReport.DevReport;
using Logix.API.Controllers.BCMReports.MTXReport.ViewModel;
using Logix.Application.DTOs.BCM.MTX;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Domain.BCM.MTX;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Logix.API.Controllers.BCMReports.MTXReport.Controller
{
	public class BCMTXController : BaseMTXApiController
	{
		private readonly IBCMMTXServiceManager _SrviesManager;

		public BCMTXController(IBCMMTXServiceManager bCMServiceManager)
		{
			_SrviesManager = bCMServiceManager;
		}

		[HttpGet("Index")]
		public async Task<IActionResult> Index(long id)
		{
			try { 
			var MatrixServicesforBcrecovery = await _SrviesManager.BcmMtxMatrixServicesforBcrecoveryService.GetOneVW(z => z.Id == id && z.IsDeleted == false);

			var MtxResourceMatrixItem = await _SrviesManager.BcmMtxResourceMatrixItemService.GetAll(z => z.MatrixServiceId == id && z.IsDeleted == false);
			var MtxResourceMatrixItems = MtxResourceMatrixItem.Data?.ToList() ?? new List<BcmMtxResourceMatrixItemDto>();
			var MtxOthersResourceMatrix = await _SrviesManager.BcmMtxOthersResourceMatrixService.GetAll(z => z.ResourceMatrixItemId == id && z.IsDeleted == false);
			var MtxOthersResourceMatrixs = MtxOthersResourceMatrix.Data?.ToList() ?? new List<BcmMtxOthersResourceMatrixDto>();
			var MtxCompetenceMatrix = await _SrviesManager.BcmMtxCompetenceMatrixService.GetAll(z => z.MatrixServiceId == id && z.IsDeleted == false);
			var MtxCompetenceMatrixs = MtxCompetenceMatrix.Data?.ToList() ?? new List<BcmMtxCompetenceMatrixDto>();

			var matrixVM = new BCMTXVM()
			{
				MatrixServicesforBcrecovery = MatrixServicesforBcrecovery.Data,
				MtxResourceMatrixItem = MtxResourceMatrixItems,
				MtxOthersResourceMatrix = MtxOthersResourceMatrixs,
				MtxCompetenceMatrix = MtxCompetenceMatrixs
			};

			BCMTXReport matrixReport = new BCMTXReport();
			matrixReport.DataSource = new List<object>() { matrixVM };
				// تحويل التقرير إلى PDF
				var reportStream = new MemoryStream();
				matrixReport.ExportToPdf(reportStream);
				reportStream.Position = 0;

				// إرجاع الملف كـ PDF
				return File(reportStream, "application/pdf", $"Report_{id}.pdf");
			}
			catch (Exception ex)
			{
				Log.Error(ex, "{Message}", ex.Message);
				return StatusCode(500, "Internal server error");
			}

		}


		[HttpGet("CallTree")]
		public async Task<IActionResult> CallTree(long id)
		{
			try { 
			var MtxCallTree = await _SrviesManager.BcmMtxCallTreeService.GetOne(z => z.Id == id && z.IsDeleted == false);

			var MtxMasterDetail = await _SrviesManager.BcmMtxMasterDetailService.GetAllVW(z => z.CalltreeId == id && z.IsDeleted == false);
			var MtxMasterDetails = MtxMasterDetail.Data?.ToList() ?? new List<BcmMtxMasterDetailsVw>();

			var callTreeVM = new BCMCallTreeVM()
			{
				MtxCallTree = MtxCallTree.Data,
				MtxMasterDetail = MtxMasterDetails,
			};

			BCMCallTreeReport callTreeReport = new BCMCallTreeReport();
			callTreeReport.DataSource = new List<object>() { callTreeVM };
				// تحويل التقرير إلى PDF
				var reportStream = new MemoryStream();
				callTreeReport.ExportToPdf(reportStream);
				reportStream.Position = 0;

				// إرجاع الملف كـ PDF
				return File(reportStream, "application/pdf", $"Report_{id}.pdf");
			}
			catch (Exception ex)
			{
				Log.Error(ex, "{Message}", ex.Message);
				return StatusCode(500, "Internal server error");
			}

		}
	}
}
