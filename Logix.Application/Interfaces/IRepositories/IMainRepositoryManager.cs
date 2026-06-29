using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.Main;

namespace Logix.Application.Interfaces.IRepositories
{
    public interface IMainRepositoryManager
    {
        ISysSystemRepository SysSystemRepository { get; }
        ISysScreenRepository SysScreenRepository { get; }
        ISysAnnouncementRepository SysAnnouncementRepository { get; }
        ISysLookupCategoryRepository SysLookupCategoryRepository { get; }
        ISysLookupDataRepository SysLookupDataRepository { get; }



        ISysDepartmentRepository SysDepartmentRepository { get; }
        ISysDepartmentCatagoryRepository SysDepartmentCatagoryRepository { get; }

        ISysScreenPermissionRepository SysScreenPermissionRepository { get; }
        ISysGroupRepository SysGroupRepository { get; }
        ISysNotificationRepository SysNotificationRepository { get; }
        ISysFileRepository SysFileRepository { get; }

        ISysPropertyValueRepository SysPropertyValueRepository { get; }
        ISysScreenPropertyRepository SysScreenPropertyRepository { get; }
        ISysScreenPermissionPropertyRepository SysScreenPermissionPropertyRepository { get; }

        ISysCustomerTypeRepository SysCustomerTypeRepository { get; }
        ISysCustomerGroupRepository SysCustomerGroupRepository { get; }

        ISysCustomerGroupAccountRepository SysCustomerGroupAccountRepository { get; }
        ISysLicenseRepository SysLicenseRepository { get; }
        ISysFavMenuRepository SysFavMenuRepository { get; }

        IInvestBranchRepository InvestBranchRepository { get; }

        ISysCustomerRepository SysCustomerRepository { get; }
        ISysCurrencyRepository SysCurrencyRepository { get; }
        ISysExchangeRateRepository SysExchangeRateRepository { get; }

        ISysCustomerBranchRepository SysCustomerBranchRepository { get; }
        ISysCitesRepository SysCitesRepository { get; }
        ISysCustomerCoTypeRepository SysCustomerCoTypeRepository { get; }
        ISysPoliciesProcedureRepository SysPoliciesProcedureRepository { get; }

        ISysVatGroupRepository SysVatGroupRepository { get; }
        ISysCustomerFileRepository SysCustomerFileRepository { get; }
        ISysCustomerContactRepository SysCustomerContactRepository { get; }

        ISysTemplateRepository SysTemplateRepository { get; }

        ISysFormRepository SysFormRepository { get; }

        ISysScreenInstalledRepository SysScreenInstalledRepository { get; }
        ISysUserRepository SysUserRepository { get; }

        IInvestEmployeeRepository InvestEmployeeRepository { get; }

        ISysUserLogTimeRepository SysUserLogTimeRepository { get; }

        ISysUserTypeRepository SysUserTypeRepository { get; }
        ISysVersionRepository SysVersionRepository { get; }
        ISysScreenWorkflowRepository SysScreenWorkflowRepository { get; }

        ISysDynamicAttributeRepository SysDynamicAttributeRepository { get; }

        ISysNotificationsSettingRepository SysNotificationsSettingRepository { get; }

        IMonthDayRepository MonthDayRepository { get; }

        ISysActivityLogRepository SysActivityLogRepository { get; }
        ISysMailServerRepository SysMailServerRepository { get; }
        ISysCalendarRepository SysCalendarRepository { get; }
        ISysCountryRepository SysCountryRepository { get; }

        IUnitOfWork UnitOfWork { get; }
        ICrmEmailTemplateAttachRepository CrmEmailTemplateAttachRepository { get; }
        IStoredProceduresRepository StoredProceduresRepository { get; }
        IDbFunctionsRepository DbFunctionsRepository { get; }
    }
}
