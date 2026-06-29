using Logix.Application.DTOs.BCM.MTX;
using Logix.Domain.BCM.MTX;

namespace MVCReport.Reports.Matrixes.ViewModels
{
	public class MatrixVM
	{
		public BcmMtxMatrixServicesforBcrecoveryVw MatrixServicesforBcrecovery { get; set; }
		public List<BcmMtxResourceMatrixItemDto> MtxResourceMatrixItem { get; set; }
		public List<BcmMtxOthersResourceMatrixDto> MtxOthersResourceMatrix { get; set; }
		public List<BcmMtxCompetenceMatrixDto> MtxCompetenceMatrix { get; set; }
	}

	public class CallTreeVM
	{
		public BcmMtxCallTreeDto MtxCallTree { get; set; }
		public List<BcmMtxMasterDetailsVw> MtxMasterDetail { get; set; }
	}
}
