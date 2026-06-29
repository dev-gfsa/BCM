using Logix.Application.Interfaces.IServices.BCM.MTX;

namespace Logix.Application.Interfaces.IServices.BCM
{
    public interface IBCMMTXServiceManager
    {

        IBcmMtxMatrixServicesforBcrecoveryService BcmMtxMatrixServicesforBcrecoveryService { get; }
        IBcmMtxResourceMatrixItemService BcmMtxResourceMatrixItemService { get; }
        IBcmMtxCommunicationMatrixService BcmMtxCommunicationMatrixService { get; }
        IBcmMtxCallTreeService BcmMtxCallTreeService { get; }
        IBcmMtxCompetenceMatrixService BcmMtxCompetenceMatrixService { get; }
        IBcmMtxOthersResourceMatrixService BcmMtxOthersResourceMatrixService { get; }
        IBcmMtxMasterDetailService BcmMtxMasterDetailService { get; }


    }
}
