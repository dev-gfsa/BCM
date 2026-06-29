using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.BCM.CDI;

namespace Logix.Application.Services.BCM
{
    public class BCMCDIServiceManager : IBCMCDIServiceManager  // CDI
    {
        private readonly IBcmCdiDocumentsTypeService bcmCdiDocumentsTypeService;
        private readonly IBcmCdiDocumentChangeRequestService bcmCdiDocumentChangeRequestService;
        private readonly IBcmCdiEffectedDocumentsWithChangeService bcmCdiEffectedDocumentsWithChangesService;
        private readonly IBcmCdiMasterListDocumentService bcmCdiMasterListDocumentService;
        private readonly IBcmCdiMasterListofRecordsItService bcmCdiMasterListofRecordsItService;
        private readonly IBcmCdiActionTakenbyQualityTeamService bcmCdiActionTakenbyQualityTeamService;
        private readonly IBcmCdiApprovingAuthorityService bcmCdiApprovingAuthorityService;
        private readonly IBcmCdiReviewingAuthorityService bcmCdiReviewingAuthorityService;


        public BCMCDIServiceManager(
             IBcmCdiDocumentsTypeService bcmCdiDocumentsTypeService,
             IBcmCdiDocumentChangeRequestService bcmCdiDocumentChangeRequestService,
             IBcmCdiEffectedDocumentsWithChangeService bcmCdiEffectedDocumentsWithChangesService,
             IBcmCdiMasterListDocumentService bcmCdiMasterListDocumentService,
             IBcmCdiMasterListofRecordsItService bcmCdiMasterListofRecordsItService,
             IBcmCdiActionTakenbyQualityTeamService bcmCdiActionTakenbyQualityTeamService,
             IBcmCdiApprovingAuthorityService bcmCdiApprovingAuthorityService,
             IBcmCdiReviewingAuthorityService bcmCdiReviewingAuthorityService

  )
        {
            this.bcmCdiDocumentsTypeService = bcmCdiDocumentsTypeService;
            this.bcmCdiDocumentChangeRequestService = bcmCdiDocumentChangeRequestService;
            this.bcmCdiEffectedDocumentsWithChangesService = bcmCdiEffectedDocumentsWithChangesService;
            this.bcmCdiMasterListDocumentService = bcmCdiMasterListDocumentService;
            this.bcmCdiMasterListofRecordsItService = bcmCdiMasterListofRecordsItService;
            this.bcmCdiActionTakenbyQualityTeamService = bcmCdiActionTakenbyQualityTeamService;
            this.bcmCdiApprovingAuthorityService = bcmCdiApprovingAuthorityService;
            this.bcmCdiReviewingAuthorityService = bcmCdiReviewingAuthorityService;


        }

        public IBcmCdiDocumentsTypeService BcmCdiDocumentsTypeService => bcmCdiDocumentsTypeService;
        public IBcmCdiDocumentChangeRequestService BcmCdiDocumentChangeRequestService => bcmCdiDocumentChangeRequestService;
        public IBcmCdiEffectedDocumentsWithChangeService BcmCdiEffectedDocumentsWithChangeService => bcmCdiEffectedDocumentsWithChangesService;
        public IBcmCdiMasterListDocumentService BcmCdiMasterListDocumentService => bcmCdiMasterListDocumentService;
        public IBcmCdiMasterListofRecordsItService BcmCdiMasterListofRecordsItService => bcmCdiMasterListofRecordsItService;
        public IBcmCdiActionTakenbyQualityTeamService BcmCdiActionTakenbyQualityTeamService => bcmCdiActionTakenbyQualityTeamService;
        public IBcmCdiApprovingAuthorityService BcmCdiApprovingAuthorityService => bcmCdiApprovingAuthorityService;
        public IBcmCdiReviewingAuthorityService BcmCdiReviewingAuthorityService => bcmCdiReviewingAuthorityService;




    }
}