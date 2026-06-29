using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM.ITDRP;

namespace Logix.Application.Interfaces.IRepositories.BCM
{
    public interface IBCMItdrpRepositoryManager
    {
        IBcmItdrpPlanRepository BcmItdrpPlanRepository { get; }
        IBcmItdrpServicesandAppRepository BcmItdrpServicesandAppRepository { get; }
        IBcmItdrpServicesAttributeRepository BcmItdrpServicesAttributeRepository { get; }
        IBcmItdrpItlocationRepository BcmItdrpItlocationRepository { get; }
        IBcmItdrpApproverRepository BcmItdrpApproverRepository { get; }
        IBcmItdrpReviewerRepository BcmItdrpReviewerRepository { get; }
        IBcmItdrpVendorRepository BcmItdrpVendorRepository { get; }
        IBcmItdrpTestPlanScheduleRepository BcmItdrpTestPlanScheduleRepository { get; }
        IBcmItdrpRelatedPlanRepository BcmItdrpRelatedPlanRepository { get; }
        IBcmItdrpRelatedDocumentRepository BcmItdrpRelatedDocumentRepository { get; }
        IBcmItdrpRecoveryTeamContactRepository BcmItdrpRecoveryTeamContactRepository { get; }
        IBcmItdrpRecoveryStepRepository BcmItdrpRecoveryStepRepository { get; }
        IBcmItdrpPeriodicRecoverTestsTypeRepository BcmItdrpPeriodicRecoverTestsTypeRepository { get; }
        IBcmItdrpPeriodicRecoverTestRepository BcmItdrpPeriodicRecoverTestRepository { get; }
        IBcmExternalCommunicationChannelRepository BcmExternalCommunicationChannelRepository { get; }
        IBcmItdrpPlanRelatedCriseEventRepository BcmItdrpPlanRelatedCriseEventRepository { get; }
        IUnitOfWork UnitOfWork { get; }
    }
}
