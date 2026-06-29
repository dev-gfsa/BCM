using Logix.Application.DTOs.BCM.MTX;
using Logix.Domain.BCM.MTX;

namespace Logix.API.Controllers.BCMReports.MTXReport.ViewModel
{
	public class BCMTXVM
	{
		public BcmMtxMatrixServicesforBcrecoveryVw MatrixServicesforBcrecovery { get; set; }
		public List<BcmMtxResourceMatrixItemDto> MtxResourceMatrixItem { get; set; }
		public List<BcmMtxOthersResourceMatrixDto> MtxOthersResourceMatrix { get; set; }
		public List<BcmMtxCompetenceMatrixDto> MtxCompetenceMatrix { get; set; }
	}

	public class BCMCallTreeVM
	{
		public BcmMtxCallTreeDto MtxCallTree { get; set; }
		public List<BcmMtxMasterDetailsVw> MtxMasterDetail { get; set; }
	}
}
