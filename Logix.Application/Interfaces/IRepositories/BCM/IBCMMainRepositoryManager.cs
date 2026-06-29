using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM.Main;

namespace Logix.Application.Interfaces.IRepositories.BCM
{
    public interface IBCMMainRepositoryManager
    {
        IBcmSkillRepository BcmSkillRepository { get; }
        IBcmPositionRepository BcmPositionRepository { get; }
        IBcmContactRepository BcmContactRepository { get; }
        IBcmVendorRepository BcmVendorRepository { get; }
        IBcmVendorServicingRepository BcmVendorServicingRepository { get; }
        IBcmVendorVendorServicingRepository BcmVendorVendorServicingRepository { get; }
        IBcmApplicationRepository BcmApplicationRepository { get; }
        IBcmApplicationDependencyRepository BcmApplicationDependencyRepository { get; }
        IBcmApplicationContactRepository BcmApplicationContactRepository { get; }
        IBcmApplicationDepartmentRepository BcmApplicationDepartmentRepository { get; }
        IBcmApplicationProActivityRepository BcmApplicationProActivityRepository { get; }
        IBcmApplicationDocumentRepository BcmApplicationDocumentRepository { get; }
        IBcmLocationRepository BcmLocationRepository { get; }
        IBcmAssetRepository BcmAssetRepository { get; }
        IBcmAssetLocationRepository BcmAssetLocationRepository { get; }
        IBcmAssetEmployeeRepository BcmAssetEmployeeRepository { get; }
        IBcmAssetFileRepository BcmAssetFileRepository { get; }
        IBcmLookupCategoryRepository BcmLookupCategoryRepository { get; }
        IBcmLookupDataRepository BcmLookupDataRepository { get; }
        IBcmPlansRepository BcmPlanRepository { get; }
        IBcmPlansTypeRepository BcmPlansTypeRepository { get; }
        IBcmNotificationRepository BcmNotificationRepository { get; }
        IUnitOfWork UnitOfWork { get; }
    }
}
