using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Interfaces.IServices.BCM.Main;

namespace Logix.Application.Services.BCM
{
    public class BCMMainServiceManager : IBCMMainServiceManager
    {
        private readonly IBcmSkillService bcmSkillService;
        private readonly IBcmPositionService bcmPositionService;
        private readonly IBcmContactService bcmContactService;
        private readonly IBcmVendorService bcmVendorService;
        private readonly IBcmVendorServicingService bcmVendorServicingService;
        private readonly IBcmVendorVendorServicingService bcmVendorVendorServicingService;
        private readonly IBcmApplicationService bcmApplicationService;
        private readonly IBcmApplicationDependencyService bcmApplicationDependencyService;
        private readonly IBcmApplicationContactService bcmApplicationContactService;
        private readonly IBcmApplicationDepartmentService bcmApplicationDepartmentService;
        private readonly IBcmApplicationProActivityService bcmApplicationProActivityService;
        private readonly IBcmApplicationDocumentService bcmApplicationDocumentService;
        private readonly IBcmLocationService bcmLocationService;
        private readonly IBcmAssetService bcmAssetService;
        private readonly IBcmAssetLocationService bcmAssetLocationService;
        private readonly IBcmAssetEmployeeService bcmAssetEmployeeService;
        private readonly IBcmAssetFileService bcmAssetFileService;
        private readonly IBcmLookupCategoryService bcmLookupCategoryService;
        private readonly IBcmLookupDataService bcmLookupDataService;
        private readonly IBcmPlansService bcmPlanService;
        private readonly IBcmPlansTypeService bcmPlansTypeService;
        private readonly IBcmNotificationService bcmNotificationService;

        public BCMMainServiceManager(
            IBcmSkillService bcmSkillService,
            IBcmPositionService bcmPositionService,
            IBcmContactService bcmContactService,
            IBcmVendorService bcmVendorService,
            IBcmVendorServicingService bcmVendorServicingService,
            IBcmVendorVendorServicingService bcmVendorVendorServicingService,
            IBcmApplicationDependencyService bcmApplicationDependencyService,
            IBcmApplicationContactService bcmApplicationContactService,
            IBcmApplicationDepartmentService bcmApplicationDepartmentService,
            IBcmApplicationProActivityService bcmApplicationProActivityService,
            IBcmApplicationDocumentService bcmApplicationDocumentService,
            IBcmApplicationService bcmApplicationService,
            IBcmLocationService bcmLocationService,
            IBcmAssetService bcmAssetService,
            IBcmAssetLocationService bcmAssetLocationService,
            IBcmAssetEmployeeService bcmAssetEmployeeService,
            IBcmAssetFileService bcmAssetFileService,
            IBcmLookupCategoryService bcmLookupCategoryService,
            IBcmLookupDataService bcmLookupDataService,
            IBcmPlansService bcmPlanService,
            IBcmPlansTypeService bcmPlansTypeService,
            IBcmNotificationService bcmNotificationService
            )
        {
            this.bcmSkillService = bcmSkillService;
            this.bcmPositionService = bcmPositionService;
            this.bcmContactService = bcmContactService;
            this.bcmVendorService = bcmVendorService;
            this.bcmVendorServicingService = bcmVendorServicingService;
            this.bcmVendorVendorServicingService = bcmVendorVendorServicingService;
            this.bcmApplicationService = bcmApplicationService;
            this.bcmApplicationDependencyService = bcmApplicationDependencyService;
            this.bcmApplicationContactService = bcmApplicationContactService;
            this.bcmApplicationDepartmentService = bcmApplicationDepartmentService;
            this.bcmApplicationProActivityService = bcmApplicationProActivityService;
            this.bcmApplicationDocumentService = bcmApplicationDocumentService;
            this.bcmLocationService = bcmLocationService;
            this.bcmAssetService = bcmAssetService;
            this.bcmAssetLocationService = bcmAssetLocationService;
            this.bcmAssetEmployeeService = bcmAssetEmployeeService;
            this.bcmAssetFileService = bcmAssetFileService;
            this.bcmLookupCategoryService = bcmLookupCategoryService;
            this.bcmLookupDataService = bcmLookupDataService;
            this.bcmPlanService = bcmPlanService;
            this.bcmPlansTypeService = bcmPlansTypeService;
            this.bcmNotificationService = bcmNotificationService;
        }
        public IBcmSkillService BcmSkillService => bcmSkillService;
        public IBcmPositionService BcmPositionService => bcmPositionService;
        public IBcmContactService BcmContactService => bcmContactService;
        public IBcmVendorService BcmVendorService => bcmVendorService;
        public IBcmVendorServicingService BcmVendorServicingService => bcmVendorServicingService;
        public IBcmVendorVendorServicingService BcmVendorVendorServicingService => bcmVendorVendorServicingService;
        public IBcmApplicationService BcmApplicationService => bcmApplicationService;
        public IBcmApplicationDependencyService BcmApplicationDependencyService => bcmApplicationDependencyService;
        public IBcmApplicationContactService BcmApplicationContactService => bcmApplicationContactService;
        public IBcmApplicationDepartmentService BcmApplicationDepartmentService => bcmApplicationDepartmentService;
        public IBcmApplicationProActivityService BcmApplicationProActivityService => bcmApplicationProActivityService;
        public IBcmApplicationDocumentService BcmApplicationDocumentService => bcmApplicationDocumentService;
        public IBcmLocationService BcmLocationService => bcmLocationService;
        public IBcmAssetService BcmAssetService => bcmAssetService;
        public IBcmAssetLocationService BcmAssetLocationService => bcmAssetLocationService;
        public IBcmAssetEmployeeService BcmAssetEmployeeService => bcmAssetEmployeeService;
        public IBcmAssetFileService BcmAssetFileService => bcmAssetFileService;
        public IBcmLookupCategoryService BcmLookupCategoryService => bcmLookupCategoryService;
        public IBcmLookupDataService BcmLookupDataService => bcmLookupDataService;
        public IBcmPlansService BcmPlanService => bcmPlanService;
        public IBcmPlansTypeService BcmPlansTypeService => bcmPlansTypeService;

        public IBcmNotificationService BcmNotificationService => bcmNotificationService;
    }
}
