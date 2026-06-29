using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Interfaces.IServices.BCM.MTX;

namespace Logix.Application.Services.BCM
{
    public class BCMMTXServiceManager : IBCMMTXServiceManager
    {
        private readonly IBcmMtxMatrixServicesforBcrecoveryService bcmMtxMatrixServicesforBcrecoveryService;
        private readonly IBcmMtxResourceMatrixItemService bcmMtxResourceMatrixItemService;
        private readonly IBcmMtxCommunicationMatrixService bcmMtxCommunicationMatrixService;
        private readonly IBcmMtxCallTreeService bcmMtxCallTreeService;
        private readonly IBcmMtxCompetenceMatrixService bcmMtxCompetenceMatrixService;
        private readonly IBcmMtxOthersResourceMatrixService bcmMtxOthersResourceMatrixService;
        private readonly IBcmMtxMasterDetailService bcmMtxMasterDetailService;



        public BCMMTXServiceManager(
             IBcmMtxMatrixServicesforBcrecoveryService bcmMtxMatrixServicesforBcrecoveryService,
             IBcmMtxResourceMatrixItemService bcmMtxResourceMatrixItemService,
             IBcmMtxCommunicationMatrixService bcmMtxCommunicationMatrixService,
             IBcmMtxCallTreeService bcmMtxCallTreeService,
             IBcmMtxCompetenceMatrixService bcmMtxCompetenceMatrixService,
             IBcmMtxOthersResourceMatrixService bcmMtxOthersResourceMatrixService,
             IBcmMtxMasterDetailService bcmMtxMasterDetailService
            )

        {
            this.bcmMtxMatrixServicesforBcrecoveryService = bcmMtxMatrixServicesforBcrecoveryService;
            this.bcmMtxResourceMatrixItemService = bcmMtxResourceMatrixItemService;
            this.bcmMtxCommunicationMatrixService = bcmMtxCommunicationMatrixService;
            this.bcmMtxCallTreeService = bcmMtxCallTreeService;
            this.bcmMtxCompetenceMatrixService = bcmMtxCompetenceMatrixService;
            this.bcmMtxOthersResourceMatrixService = bcmMtxOthersResourceMatrixService;
            this.bcmMtxMasterDetailService = bcmMtxMasterDetailService;
        }

        public IBcmMtxMatrixServicesforBcrecoveryService BcmMtxMatrixServicesforBcrecoveryService => bcmMtxMatrixServicesforBcrecoveryService;
        public IBcmMtxResourceMatrixItemService BcmMtxResourceMatrixItemService => bcmMtxResourceMatrixItemService;
        public IBcmMtxCommunicationMatrixService BcmMtxCommunicationMatrixService => bcmMtxCommunicationMatrixService;
        public IBcmMtxCallTreeService BcmMtxCallTreeService => bcmMtxCallTreeService;
        public IBcmMtxCompetenceMatrixService BcmMtxCompetenceMatrixService => bcmMtxCompetenceMatrixService;
        public IBcmMtxOthersResourceMatrixService BcmMtxOthersResourceMatrixService => bcmMtxOthersResourceMatrixService;
        public IBcmMtxMasterDetailService BcmMtxMasterDetailService => bcmMtxMasterDetailService;

    }
}
