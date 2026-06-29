using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM.BIA;

namespace Logix.Application.Interfaces.IRepositories.BCM
{
    public interface IBCMBIARepositoryManager //BIA
    {
        IBcmBiaAssessmentRepository BcmBiaAssessmentRepository { get; }
        IBcmBiaPeriodImpactRepository BcmBiaPeriodImpactRepository { get; }
        IBcmBiaImpactPeriodRepository BcmBiaImpactPeriodRepository { get; }
        IBcmBiaImpactCriteriaRepository BcmBiaImpactCriteriaRepository { get; }
        IBcmBiaImpactRepository BcmBiaImpactRepository { get; }
        IBcmBiaDependencyRepository BcmBiaDependencyRepository { get; }
        IBcmBiaOtherDependencyRepository BcmBiaOtherDependencyRepository { get; }
        IBcmBiaDependencyOwnerRepository BcmBiaDependencyOwnerRepository { get; }
        IBcmBiaBFCategoryRepository BcmBiaBFCategoryRepository { get; }
        IBcmBiaBFOptionRepository BcmBiaBFOptionRepository { get; }
        IBcmBiaBFOptionDetailRepository BcmBiaBFOptionDetailRepository { get; }
        IBcmBiaMMRRepository BcmBiaMMRRepository { get; }
        IBcmBiaRPORepository BcmBiaRPORepository { get; }
        IBcmBiaResourcesRequiredRepository BcmBiaResourcesRequiredRepository { get; }
        IBcmBiaInterRelatedActivityRepository BcmBiaInterRelatedActivityRepository { get; }
        IBcmBiaProcessDependencyRepository BcmBiaProcessDependencyRepository { get; }
        IBcmBiaLocationDependencyRepository BcmBiaLocationDependencyRepository { get; }
        IBcmBiaCompletionHistoryRepository BcmBiaCompletionHistoryRepository { get; }
        IBcmBiaApprovalRepository BcmBiaApprovalRepository { get; }
        IBcmBiaReviewerRepository BcmBiaReviewerRepository { get; }
        IBcmBiaAuthorRepository BcmBiaAuthorRepository { get; }
        IBcmBiaReferenceRepository BcmBiaReferenceRepository { get; }
        IUnitOfWork UnitOfWork { get; }
    }
}
