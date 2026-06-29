using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IRepositories.BCM.BIA;

namespace Logix.Infrastructure.Repositories.BCM.BIA
{
    public class BCMBIARepositoryManager : IBCMBIARepositoryManager //BIA
    {
        private readonly IBcmBiaAssessmentRepository bcmBiaAssessmentRepository;
        private readonly IBcmBiaPeriodImpactRepository bcmBiaPeriodImpactRepository;
        private readonly IBcmBiaImpactPeriodRepository bcmBiaImpactPeriodRepository;
        private readonly IBcmBiaImpactCriteriaRepository bcmBiaImpactCriteriaRepository;
        private readonly IBcmBiaImpactRepository bcmBiaImpactRepository;
        private readonly IBcmBiaDependencyRepository bcmBiaDependencyRepository;
        private readonly IBcmBiaOtherDependencyRepository bcmBiaOtherDependencyRepository;
        private readonly IBcmBiaDependencyOwnerRepository bcmBiaDependencyOwnerRepository;
        private readonly IBcmBiaBFCategoryRepository bcmBiaBFCategoryRepository;
        private readonly IBcmBiaBFOptionRepository bcmBiaBFOptionRepository;
        private readonly IBcmBiaBFOptionDetailRepository bcmBiaBFOptionDetailRepository;
        private readonly IBcmBiaMMRRepository bcmBiaMMRRepository;
        private readonly IBcmBiaRPORepository bcmBiaRPORepository;
        private readonly IBcmBiaResourcesRequiredRepository bcmBiaResourcesRequiredRepository;
        private readonly IBcmBiaInterRelatedActivityRepository bcmBiaInterRelatedActivityRepository;
        private readonly IBcmBiaProcessDependencyRepository bcmBiaProcessDependencyRepository;
        private readonly IBcmBiaLocationDependencyRepository bcmBiaLocationDependencyRepository;
        private readonly IBcmBiaCompletionHistoryRepository bcmBiaCompletionHistoryRepository;
        private readonly IBcmBiaApprovalRepository bcmBiaApprovalRepository;
        private readonly IBcmBiaReviewerRepository bcmBiaReviewerRepository;
        private readonly IBcmBiaAuthorRepository bcmBiaAuthorRepository;
        private readonly IBcmBiaReferenceRepository bcmBiaReferenceRepository;
        private readonly IUnitOfWork unitOfWork;


        public BCMBIARepositoryManager(
            IBcmBiaAssessmentRepository bcmBiaAssessmentRepository,
            IBcmBiaPeriodImpactRepository bcmBiaPeriodImpactRepository,
            IBcmBiaImpactPeriodRepository bcmBiaImpactPeriodRepository,
            IBcmBiaImpactCriteriaRepository bcmBiaImpactCriteriaRepository,
            IBcmBiaImpactRepository bcmBiaImpactRepository,
            IBcmBiaDependencyRepository bcmBiaDependencyRepository,
            IBcmBiaOtherDependencyRepository bcmBiaOtherDependencyRepository,
            IBcmBiaDependencyOwnerRepository bcmBiaDependencyOwnerRepository,
            IBcmBiaBFCategoryRepository bcmBiaBFCategoryRepository,
            IBcmBiaBFOptionRepository bcmBiaBFOptionRepository,
            IBcmBiaBFOptionDetailRepository bcmBiaBFOptionDetailRepository,
            IBcmBiaMMRRepository bcmBiaMMRRepository,
            IBcmBiaRPORepository bcmBiaRPORepository,
            IBcmBiaResourcesRequiredRepository bcmBiaResourcesRequiredRepository,
            IBcmBiaInterRelatedActivityRepository bcmBiaInterRelatedActivityRepository,
            IBcmBiaProcessDependencyRepository bcmBiaProcessDependencyRepository,
            IBcmBiaLocationDependencyRepository bcmBiaLocationDependencyRepository,
            IBcmBiaCompletionHistoryRepository bcmBiaCompletionHistoryRepository,
            IBcmBiaApprovalRepository bcmBiaApprovalRepository,
            IBcmBiaReviewerRepository bcmBiaReviewerRepository,
            IBcmBiaAuthorRepository bcmBiaAuthorRepository,
            IBcmBiaReferenceRepository bcmBiaReferenceRepository,
            IUnitOfWork unitOfWork
            )
        {
            this.bcmBiaAssessmentRepository = bcmBiaAssessmentRepository;
            this.bcmBiaPeriodImpactRepository = bcmBiaPeriodImpactRepository;
            this.bcmBiaImpactPeriodRepository = bcmBiaImpactPeriodRepository;
            this.bcmBiaImpactCriteriaRepository = bcmBiaImpactCriteriaRepository;
            this.bcmBiaImpactRepository = bcmBiaImpactRepository;
            this.bcmBiaDependencyRepository = bcmBiaDependencyRepository;
            this.bcmBiaOtherDependencyRepository = bcmBiaOtherDependencyRepository;
            this.bcmBiaDependencyOwnerRepository = bcmBiaDependencyOwnerRepository;
            this.bcmBiaBFCategoryRepository = bcmBiaBFCategoryRepository;
            this.bcmBiaBFOptionRepository = bcmBiaBFOptionRepository;
            this.bcmBiaBFOptionDetailRepository = bcmBiaBFOptionDetailRepository;
            this.bcmBiaMMRRepository = bcmBiaMMRRepository;
            this.bcmBiaRPORepository = bcmBiaRPORepository;
            this.bcmBiaResourcesRequiredRepository = bcmBiaResourcesRequiredRepository;
            this.bcmBiaInterRelatedActivityRepository = bcmBiaInterRelatedActivityRepository;
            this.bcmBiaProcessDependencyRepository = bcmBiaProcessDependencyRepository;
            this.bcmBiaLocationDependencyRepository = bcmBiaLocationDependencyRepository;
            this.bcmBiaCompletionHistoryRepository = bcmBiaCompletionHistoryRepository;
            this.bcmBiaApprovalRepository = bcmBiaApprovalRepository;
            this.bcmBiaReviewerRepository = bcmBiaReviewerRepository;
            this.bcmBiaAuthorRepository = bcmBiaAuthorRepository;
            this.bcmBiaReferenceRepository = bcmBiaReferenceRepository;
            this.unitOfWork = unitOfWork;
        }

        public IBcmBiaAssessmentRepository BcmBiaAssessmentRepository => bcmBiaAssessmentRepository;
        public IBcmBiaPeriodImpactRepository BcmBiaPeriodImpactRepository => bcmBiaPeriodImpactRepository;
        public IBcmBiaImpactPeriodRepository BcmBiaImpactPeriodRepository => bcmBiaImpactPeriodRepository;
        public IBcmBiaImpactCriteriaRepository BcmBiaImpactCriteriaRepository => bcmBiaImpactCriteriaRepository;
        public IBcmBiaImpactRepository BcmBiaImpactRepository => bcmBiaImpactRepository;
        public IBcmBiaDependencyRepository BcmBiaDependencyRepository => bcmBiaDependencyRepository;
        public IBcmBiaOtherDependencyRepository BcmBiaOtherDependencyRepository => bcmBiaOtherDependencyRepository;
        public IBcmBiaDependencyOwnerRepository BcmBiaDependencyOwnerRepository => bcmBiaDependencyOwnerRepository;
        public IBcmBiaBFCategoryRepository BcmBiaBFCategoryRepository => bcmBiaBFCategoryRepository;
        public IBcmBiaBFOptionRepository BcmBiaBFOptionRepository => bcmBiaBFOptionRepository;
        public IBcmBiaBFOptionDetailRepository BcmBiaBFOptionDetailRepository => bcmBiaBFOptionDetailRepository;
        public IBcmBiaMMRRepository BcmBiaMMRRepository => bcmBiaMMRRepository;
        public IBcmBiaRPORepository BcmBiaRPORepository => bcmBiaRPORepository;
        public IBcmBiaResourcesRequiredRepository BcmBiaResourcesRequiredRepository => bcmBiaResourcesRequiredRepository;
        public IBcmBiaInterRelatedActivityRepository BcmBiaInterRelatedActivityRepository => bcmBiaInterRelatedActivityRepository;
        public IBcmBiaProcessDependencyRepository BcmBiaProcessDependencyRepository => bcmBiaProcessDependencyRepository;
        public IBcmBiaLocationDependencyRepository BcmBiaLocationDependencyRepository => bcmBiaLocationDependencyRepository;
        public IBcmBiaCompletionHistoryRepository BcmBiaCompletionHistoryRepository => bcmBiaCompletionHistoryRepository;
        public IBcmBiaApprovalRepository BcmBiaApprovalRepository => bcmBiaApprovalRepository;
        public IBcmBiaReviewerRepository BcmBiaReviewerRepository => bcmBiaReviewerRepository;
        public IBcmBiaAuthorRepository BcmBiaAuthorRepository => bcmBiaAuthorRepository;
        public IBcmBiaReferenceRepository BcmBiaReferenceRepository => bcmBiaReferenceRepository;
        public IUnitOfWork UnitOfWork => unitOfWork;

    }
}
