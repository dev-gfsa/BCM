using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM.CDI;

namespace Logix.Application.Interfaces.IRepositories.BCM
{
    public interface IBCMCDIRepositoryManager // CDI
    {

        IBcmCdiActionTakenbyQualityTeamRepository BcmCdiActionTakenbyQualityTeamRepository { get; }
        IBcmCdiApprovingAuthorityRepository BcmCdiApprovingAuthorityRepository { get; }
        IBcmCdiDocumentsTypeRepository BcmCdiDocumentsTypeRepository { get; }
        IBcmCdiDocumentChangeRequestRepository BcmCdiDocumentChangeRequestRepository { get; }
        IBcmCdiMasterListDocumentRepository BcmCdiMasterListDocumentRepository { get; }
        IBcmCdiMasterListofRecordsItRepository BcmCdiMasterListofRecordsItRepository { get; }
        IBcmCdiReviewingAuthorityRepository BcmCdiReviewingAuthorityRepository { get; }
        IBcmCdiEffectedDocumentsWithChangeRepository BcmCdiEffectedDocumentsWithChangeRepository { get; }

        IUnitOfWork UnitOfWork { get; }
    }
}
