using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IRepositories.BCM.Main;

namespace Logix.Infrastructure.Repositories.BCM
{
    public class BCMMainRepositoryManager : IBCMMainRepositoryManager
    {
        private readonly IBcmSkillRepository bcmSkillRepository;
        private readonly IBcmPositionRepository bcmPositionRepository;
        private readonly IBcmContactRepository bcmContactRepository;
        private readonly IBcmVendorRepository bcmVendorRepository;
        private readonly IBcmVendorServicingRepository bcmVendorServicingRepository;
        private readonly IBcmVendorVendorServicingRepository bcmVendorVendorServicingRepository;
        private readonly IBcmApplicationRepository bcmApplicationRepository;
        private readonly IBcmApplicationDependencyRepository bcmApplicationDependencyRepository;
        private readonly IBcmApplicationContactRepository bcmApplicationContactRepository;
        private readonly IBcmApplicationDepartmentRepository bcmApplicationDepartmentRepository;
        private readonly IBcmApplicationProActivityRepository bcmApplicationProActivityRepository;
        private readonly IBcmApplicationDocumentRepository bcmApplicationDocumentRepository;
        private readonly IBcmLocationRepository bcmLocationRepository;
        private readonly IBcmAssetRepository bcmAssetRepository;
        private readonly IBcmAssetLocationRepository bcmAssetLocationRepository;
        private readonly IBcmAssetEmployeeRepository bcmAssetEmployeeRepository;
        private readonly IBcmAssetFileRepository bcmAssetFileRepository;
        private readonly IBcmLookupCategoryRepository bcmLookupCategoryRepository;
        private readonly IBcmLookupDataRepository bcmLookupDataRepository;
        private readonly IBcmPlansRepository bcmPlanRepository;
        private readonly IBcmPlansTypeRepository bcmPlansTypeRepository;
        private readonly IUnitOfWork unitOfWork;
        private readonly IBcmNotificationRepository bcmNotificationRepository;


        public BCMMainRepositoryManager(
            IBcmSkillRepository bcmSkillRepository,
            IBcmPositionRepository bcmPositionRepository,
            IBcmContactRepository bcmContactRepository,
            IBcmVendorRepository bcmVendorRepository,
            IBcmVendorServicingRepository bcmVendorServicingRepository,
            IBcmVendorVendorServicingRepository bcmVendorVendorServicingRepository,
            IBcmApplicationRepository bcmApplicationRepository,
            IBcmApplicationDependencyRepository bcmApplicationDependencyRepository,
            IBcmApplicationContactRepository bcmApplicationContactRepository,
            IBcmApplicationDepartmentRepository bcmApplicationDepartmentRepository,
            IBcmApplicationProActivityRepository bcmApplicationProActivityRepository,
            IBcmApplicationDocumentRepository bcmApplicationDocumentRepository,
            IBcmLocationRepository bcmLocationRepository,
            IBcmAssetRepository bcmAssetRepository,
            IBcmAssetLocationRepository bcmAssetLocationRepository,
            IBcmAssetEmployeeRepository bcmAssetEmployeeRepository,
            IBcmAssetFileRepository bcmAssetFileRepository,
            IBcmLookupCategoryRepository bcmLookupCategoryRepository,
            IBcmLookupDataRepository bcmLookupDataRepository,
            IBcmPlansRepository bcmPlanRepository,
            IBcmPlansTypeRepository bcmPlansTypeRepository,
            IUnitOfWork unitOfWork,
            IBcmNotificationRepository bcmNotificationRepository
            )
        {
            this.bcmSkillRepository = bcmSkillRepository;
            this.bcmPositionRepository = bcmPositionRepository;
            this.bcmContactRepository = bcmContactRepository;
            this.bcmVendorRepository = bcmVendorRepository;
            this.bcmVendorServicingRepository = bcmVendorServicingRepository;
            this.bcmVendorVendorServicingRepository = bcmVendorVendorServicingRepository;
            this.bcmApplicationRepository = bcmApplicationRepository;
            this.bcmApplicationDependencyRepository = bcmApplicationDependencyRepository;
            this.bcmApplicationContactRepository = bcmApplicationContactRepository;
            this.bcmApplicationDepartmentRepository = bcmApplicationDepartmentRepository;
            this.bcmApplicationProActivityRepository = bcmApplicationProActivityRepository;
            this.bcmApplicationDocumentRepository = bcmApplicationDocumentRepository;
            this.bcmLocationRepository = bcmLocationRepository;
            this.bcmAssetRepository = bcmAssetRepository;
            this.bcmAssetLocationRepository = bcmAssetLocationRepository;
            this.bcmAssetEmployeeRepository = bcmAssetEmployeeRepository;
            this.bcmAssetFileRepository = bcmAssetFileRepository;
            this.bcmLookupCategoryRepository = bcmLookupCategoryRepository;
            this.bcmLookupDataRepository = bcmLookupDataRepository;
            this.bcmPlanRepository = bcmPlanRepository;
            this.bcmPlansTypeRepository = bcmPlansTypeRepository;
            this.bcmNotificationRepository = bcmNotificationRepository;
            this.unitOfWork = unitOfWork;
        }


        public IBcmSkillRepository BcmSkillRepository => bcmSkillRepository;
        public IBcmPositionRepository BcmPositionRepository => bcmPositionRepository;
        public IBcmContactRepository BcmContactRepository => bcmContactRepository;
        public IBcmVendorRepository BcmVendorRepository => bcmVendorRepository;
        public IBcmVendorServicingRepository BcmVendorServicingRepository => bcmVendorServicingRepository;
        public IBcmVendorVendorServicingRepository BcmVendorVendorServicingRepository => bcmVendorVendorServicingRepository;
        public IBcmApplicationRepository BcmApplicationRepository => bcmApplicationRepository;
        public IBcmApplicationDependencyRepository BcmApplicationDependencyRepository => bcmApplicationDependencyRepository;
        public IBcmApplicationContactRepository BcmApplicationContactRepository => bcmApplicationContactRepository;
        public IBcmApplicationDepartmentRepository BcmApplicationDepartmentRepository => bcmApplicationDepartmentRepository;
        public IBcmApplicationProActivityRepository BcmApplicationProActivityRepository => bcmApplicationProActivityRepository;
        public IBcmApplicationDocumentRepository BcmApplicationDocumentRepository => bcmApplicationDocumentRepository;
        public IBcmLocationRepository BcmLocationRepository => bcmLocationRepository;
        public IBcmAssetRepository BcmAssetRepository => bcmAssetRepository;
        public IBcmAssetLocationRepository BcmAssetLocationRepository => bcmAssetLocationRepository;
        public IBcmAssetEmployeeRepository BcmAssetEmployeeRepository => bcmAssetEmployeeRepository;
        public IBcmAssetFileRepository BcmAssetFileRepository => bcmAssetFileRepository;
        public IBcmLookupCategoryRepository BcmLookupCategoryRepository => bcmLookupCategoryRepository;
        public IBcmLookupDataRepository BcmLookupDataRepository => bcmLookupDataRepository;
        public IBcmPlansRepository BcmPlanRepository => bcmPlanRepository;
        public IBcmPlansTypeRepository BcmPlansTypeRepository => bcmPlansTypeRepository;
        public IUnitOfWork UnitOfWork => unitOfWork;

        public IBcmNotificationRepository BcmNotificationRepository => bcmNotificationRepository;
    }
}
