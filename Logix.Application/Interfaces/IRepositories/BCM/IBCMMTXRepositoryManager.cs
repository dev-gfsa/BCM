using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM.MTX;

namespace Logix.Application.Interfaces.IRepositories.BCM
{
    public interface IBCMMTXRepositoryManager // 
    {

        IBcmMtxMatrixServicesforBcrecoveryRepository BcmMtxMatrixServicesforBcrecoveryRepository { get; }
        IBcmMtxResourceMatrixItemRepository BcmMtxResourceMatrixItemRepository { get; }
        IBcmMtxCommunicationMatrixRepository BcmMtxCommunicationMatrixRepository { get; }
        IBcmMtxCallTreeRepository BcmMtxCallTreeRepository { get; }
        IBcmMtxCompetenceMatrixRepository BcmMtxCompetenceMatrixRepository { get; }
        IBcmMtxOthersResourceMatrixRepository BcmMtxOthersResourceMatrixRepository { get; }
        IBcmMtxMasterDetailRepository BcmMtxMasterDetailRepository { get; }
        IUnitOfWork UnitOfWork { get; }
    }
}
