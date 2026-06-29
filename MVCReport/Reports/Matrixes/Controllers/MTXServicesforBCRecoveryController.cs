using Logix.Application.DTOs.BCM.COP;
using Logix.Application.DTOs.BCM.MTX;
using Logix.Application.Interfaces.IServices.BCM;
using Logix.Domain.BCM.COP;
using Logix.Domain.BCM.MTX;
using Microsoft.AspNetCore.Mvc;
using MVCReport.Reports.COP.DevReports;
using MVCReport.Reports.COP.ViewModels;
using MVCReport.Reports.Matrixes.DevReports;
using MVCReport.Reports.Matrixes.ViewModels;

namespace MVCReport.Reports.Matrixes.Controllers
{
	public class MTXServicesforBCRecoveryController : Controller
	{
		private readonly IBCMMTXServiceManager _SrviesManager;

		public MTXServicesforBCRecoveryController(IBCMMTXServiceManager bCMServiceManager)
		{
			_SrviesManager = bCMServiceManager;
		}

		[HttpGet]
		public async Task<IActionResult> Index(long id)
		{
			var MatrixServicesforBcrecovery = await _SrviesManager.BcmMtxMatrixServicesforBcrecoveryService.GetOneVW(z => z.Id == id && z.IsDeleted == false);

			var MtxResourceMatrixItem = await _SrviesManager.BcmMtxResourceMatrixItemService.GetAll(z => z.MatrixServiceId == id && z.IsDeleted == false);
			var MtxResourceMatrixItems = MtxResourceMatrixItem.Data?.ToList() ?? new List<BcmMtxResourceMatrixItemDto>();
			var MtxOthersResourceMatrix = await _SrviesManager.BcmMtxOthersResourceMatrixService.GetAll(z => z.ResourceMatrixItemId == id && z.IsDeleted == false);
			var MtxOthersResourceMatrixs = MtxOthersResourceMatrix.Data?.ToList() ?? new List<BcmMtxOthersResourceMatrixDto>();
			var MtxCompetenceMatrix = await _SrviesManager.BcmMtxCompetenceMatrixService.GetAll(z => z.MatrixServiceId == id && z.IsDeleted == false);
			var MtxCompetenceMatrixs = MtxCompetenceMatrix.Data?.ToList() ?? new List<BcmMtxCompetenceMatrixDto>();

			var matrixVM = new MatrixVM()
			{
				MatrixServicesforBcrecovery = MatrixServicesforBcrecovery.Data,
				MtxResourceMatrixItem = MtxResourceMatrixItems,
				MtxOthersResourceMatrix = MtxOthersResourceMatrixs,
				MtxCompetenceMatrix = MtxCompetenceMatrixs
			};

			MatrixReport matrixReport = new MatrixReport();
			matrixReport.DataSource = new List<object>() { matrixVM };
			ViewData["Report"] = matrixReport;

			return View("~/Views/_ReportViewer.cshtml");
		}



		public async Task<IActionResult> CallTres(long id)
		{
			var MtxCallTree = await _SrviesManager.BcmMtxCallTreeService.GetOne(z => z.Id == id && z.IsDeleted == false);

			var MtxMasterDetail = await _SrviesManager.BcmMtxMasterDetailService.GetAllVW(z => z.CalltreeId == id && z.IsDeleted == false);
			var MtxMasterDetails = MtxMasterDetail.Data?.ToList() ?? new List<BcmMtxMasterDetailsVw>();
			
			var callTreeVM = new CallTreeVM()
			{
				MtxCallTree = MtxCallTree.Data,
				MtxMasterDetail = MtxMasterDetails,
			};

			CallTreeReport callTreeReport = new CallTreeReport();
			callTreeReport.DataSource = new List<object>() { callTreeVM };
			ViewData["Report"] = callTreeReport;

			return View("~/Views/_ReportViewer.cshtml");
		}
	}
}
