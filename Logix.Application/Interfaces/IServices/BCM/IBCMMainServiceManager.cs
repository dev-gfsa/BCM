using Logix.Application.Interfaces.IServices.BCM.Main;


namespace Logix.Application.Interfaces.IServices.BCM
{
    public interface IBCMMainServiceManager
    {
        IBcmSkillService BcmSkillService { get; }
        IBcmPositionService BcmPositionService { get; }
        IBcmContactService BcmContactService { get; }
        IBcmVendorService BcmVendorService { get; }
        IBcmVendorServicingService BcmVendorServicingService { get; }
        IBcmVendorVendorServicingService BcmVendorVendorServicingService { get; }
        IBcmApplicationService BcmApplicationService { get; }
        IBcmApplicationDependencyService BcmApplicationDependencyService { get; }
        IBcmApplicationContactService BcmApplicationContactService { get; }
        IBcmApplicationDepartmentService BcmApplicationDepartmentService { get; }
        IBcmApplicationProActivityService BcmApplicationProActivityService { get; }
        IBcmApplicationDocumentService BcmApplicationDocumentService { get; }
        IBcmLocationService BcmLocationService { get; }
        IBcmAssetService BcmAssetService { get; }
        IBcmAssetLocationService BcmAssetLocationService { get; }
        IBcmAssetEmployeeService BcmAssetEmployeeService { get; }
        IBcmAssetFileService BcmAssetFileService { get; }
        IBcmLookupCategoryService BcmLookupCategoryService { get; }
        IBcmLookupDataService BcmLookupDataService { get; }
        IBcmPlansService BcmPlanService { get; }
        IBcmPlansTypeService BcmPlansTypeService { get; }
        IBcmNotificationService BcmNotificationService { get; }
    }
}
