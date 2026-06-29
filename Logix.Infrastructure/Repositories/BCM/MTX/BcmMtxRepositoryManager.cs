using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IRepositories.BCM.MTX;

namespace Logix.Infrastructure.Repositories.BCM.MTX
{
    public class BcmMtxRepositoryManager : IBCMMTXRepositoryManager
    {
        private readonly IBcmMtxMatrixServicesforBcrecoveryRepository bcmMtxMatrixServicesforBcrecoveryRepository;
        private readonly IBcmMtxResourceMatrixItemRepository bcmMtxResourceMatrixItemRepository;
        private readonly IBcmMtxCommunicationMatrixRepository bcmMtxCommunicationMatrixRepository;
        private readonly IBcmMtxCallTreeRepository bcmMtxCallTreeRepository;
        private readonly IBcmMtxCompetenceMatrixRepository bcmMtxCompetenceMatrixRepository;
        private readonly IBcmMtxOthersResourceMatrixRepository bcmMtxOthersResourceMatrixRepository;
        private readonly IBcmMtxMasterDetailRepository bcmMtxMasterDetailRepository;

        private readonly IUnitOfWork unitOfWork;

        public BcmMtxRepositoryManager(
             IBcmMtxMatrixServicesforBcrecoveryRepository bcmMtxMatrixServicesforBcrecoveryRepository,
             IBcmMtxResourceMatrixItemRepository bcmMtxResourceMatrixItemRepository,
             IBcmMtxCommunicationMatrixRepository bcmMtxCommunicationMatrixRepository,
             IBcmMtxCallTreeRepository bcmMtxCallTreeRepository,
             IBcmMtxCompetenceMatrixRepository bcmMtxCompetenceMatrixRepository,
             IBcmMtxOthersResourceMatrixRepository bcmMtxOthersResourceMatrixRepository,
             IBcmMtxMasterDetailRepository bcmMtxMasterDetailRepository,
             IUnitOfWork unitOfWork
            )
        {
            this.bcmMtxMatrixServicesforBcrecoveryRepository = bcmMtxMatrixServicesforBcrecoveryRepository;
            this.bcmMtxResourceMatrixItemRepository = bcmMtxResourceMatrixItemRepository;
            this.bcmMtxCommunicationMatrixRepository = bcmMtxCommunicationMatrixRepository;
            this.bcmMtxCallTreeRepository = bcmMtxCallTreeRepository;
            this.bcmMtxCompetenceMatrixRepository = bcmMtxCompetenceMatrixRepository;
            this.bcmMtxOthersResourceMatrixRepository = bcmMtxOthersResourceMatrixRepository;
            this.bcmMtxMasterDetailRepository = bcmMtxMasterDetailRepository;
            this.unitOfWork = unitOfWork;
        }
        public IBcmMtxMatrixServicesforBcrecoveryRepository BcmMtxMatrixServicesforBcrecoveryRepository => bcmMtxMatrixServicesforBcrecoveryRepository;
        public IBcmMtxResourceMatrixItemRepository BcmMtxResourceMatrixItemRepository => bcmMtxResourceMatrixItemRepository;
        public IBcmMtxCommunicationMatrixRepository BcmMtxCommunicationMatrixRepository => bcmMtxCommunicationMatrixRepository;
        public IBcmMtxCallTreeRepository BcmMtxCallTreeRepository => bcmMtxCallTreeRepository;
        public IBcmMtxCompetenceMatrixRepository BcmMtxCompetenceMatrixRepository => bcmMtxCompetenceMatrixRepository;
        public IBcmMtxOthersResourceMatrixRepository BcmMtxOthersResourceMatrixRepository => bcmMtxOthersResourceMatrixRepository;
        public IBcmMtxMasterDetailRepository BcmMtxMasterDetailRepository => bcmMtxMasterDetailRepository;
        public IUnitOfWork UnitOfWork => unitOfWork;
    }


}

