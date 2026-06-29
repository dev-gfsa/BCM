using Logix.Application.Interfaces.IServices.BCM.CDI;

namespace Logix.Application.Interfaces.IServices
{
    public interface IBCMCDIServiceManager
    {
        IBcmCdiMasterListDocumentService BcmCdiMasterListDocumentService { get; }
        IBcmCdiMasterListofRecordsItService BcmCdiMasterListofRecordsItService { get; }
        IBcmCdiReviewingAuthorityService BcmCdiReviewingAuthorityService { get; }
        IBcmCdiDocumentChangeRequestService BcmCdiDocumentChangeRequestService { get; }
        IBcmCdiEffectedDocumentsWithChangeService BcmCdiEffectedDocumentsWithChangeService { get; }
        IBcmCdiDocumentsTypeService BcmCdiDocumentsTypeService { get; }
        IBcmCdiApprovingAuthorityService BcmCdiApprovingAuthorityService { get; }
        IBcmCdiActionTakenbyQualityTeamService BcmCdiActionTakenbyQualityTeamService { get; }


    }

}
