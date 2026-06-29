using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM.Main;
using Logix.Application.Interfaces.IRepositories.Main;

namespace Logix.Infrastructure.Repositories
{
    public class MainRepositoryManager : IMainRepositoryManager
    {
        private readonly ISysSystemRepository sysSystemRepository;
        private readonly ISysScreenRepository sysScreenRepository;
        private readonly ISysAnnouncementRepository sysAnnouncementRepository;
        private readonly ISysLookupDataRepository sysLookupDataRepository;
        private readonly ISysLookupCategoryRepository sysLookupCategoryRepository;
        private readonly ISysDepartmentRepository sysDepartmentRepository;
        private readonly ISysDepartmentCatagoryRepository sysDepartmentCatagoryRepository;
        private readonly ISysGroupRepository sysGroupRepository;
        private readonly ISysScreenPermissionRepository sysScreenPermissionRepository;
        private readonly ISysNotificationRepository sysNotificationRepository;

        private readonly ISysPropertyValueRepository sysPropertyValueRepository;
        private readonly ISysScreenPropertyRepository sysScreenPropertyRepository;
        private readonly ISysScreenPermissionPropertyRepository sysScreenPermissionPropertyRepository;
        private readonly ISysFileRepository sysFileRepository;

        private readonly ISysCustomerTypeRepository sysCustomerTypeRepository;
        private readonly ISysCustomerGroupRepository sysCustomerGroupRepository;
        private readonly ISysCustomerGroupAccountRepository sysCustomerGroupAccountRepository;
        private readonly ISysLicenseRepository sysLicenseRepository;
        private readonly ISysFavMenuRepository sysFavMenuRepository;

        private readonly IInvestBranchRepository investBranchRepository;

        private readonly ISysCustomerRepository sysCustomerRepository;
        private readonly ISysCurrencyRepository sysCurrencyRepository;
        private readonly ISysExchangeRateRepository sysExchangeRateRepository;
        private readonly ISysCitesRepository sysCitesRepository;
        private readonly IUnitOfWork unitOfWork;

        private readonly ISysCustomerBranchRepository sysCustomerBranchRepository;
        private readonly ISysCustomerCoTypeRepository sysCustomerCoTypeRepository;
        private readonly ISysVatGroupRepository sysVatGroupRepository;
        private readonly ISysCustomerFileRepository sysCustomerFileRepository;
        private readonly ISysCustomerContactRepository sysCustomerContactRepository;
        private readonly ISysPoliciesProcedureRepository sysPoliciesProcedureRepository;

        private readonly ISysTemplateRepository sysTemplateRepository;
        private readonly ISysFormRepository sysFormRepository;

        private readonly ISysScreenInstalledRepository sysScreenInstalledRepository;

        private readonly ISysUserRepository sysUserRepository;

        private readonly IInvestEmployeeRepository investEmployeeRepository;
        private readonly ISysUserLogTimeRepository sysUserLogTimeRepository;
        private readonly ISysUserTypeRepository sysUserTypeRepository;
        private readonly ISysVersionRepository sysVersionRepository;
        private readonly ISysScreenWorkflowRepository sysScreenWorkflowRepository;

        private readonly ISysDynamicAttributeRepository sysDynamicAttributeRepository;
        private readonly IMonthDayRepository monthDayRepository;

        private readonly ISysNotificationsSettingRepository sysNotificationsSettingRepository;
        private readonly ISysMailServerRepository sysMailServerRepository;
        private readonly ISysActivityLogRepository sysActivityLogRepository;
        private readonly ISysCalendarRepository sysCalendarRepository;
        private readonly ISysCountryRepository sysCountryRepository;
        private readonly ICrmEmailTemplateAttachRepository crmEmailTemplateAttachRepository;
        private readonly IStoredProceduresRepository storedProceduresRepository;
        private readonly IDbFunctionsRepository dbFunctionsRepository;
        private readonly IBcmNotificationRepository bcmNotificationRepository;

        public MainRepositoryManager(
            ISysSystemRepository sysSystemRepository,
            ISysScreenRepository sysScreenRepository,
            ISysAnnouncementRepository sysAnnouncementRepository,
            ISysLookupDataRepository sysLookupDataRepository,
            ISysLookupCategoryRepository sysLookupCategoryRepository,
            ISysDepartmentRepository sysDepartmentRepository,
            ISysDepartmentCatagoryRepository sysDepartmentCatagoryRepository,
            ISysGroupRepository sysGroupRepository,
            ISysScreenPermissionRepository sysScreenPermissionRepository,
            ISysNotificationRepository sysNotificationRepository,

            ISysPropertyValueRepository sysPropertyValueRepository,
            ISysScreenPropertyRepository sysScreenPropertyRepository,
            ISysScreenPermissionPropertyRepository sysScreenPermissionPropertyRepository,
            ISysFileRepository sysFileRepository,

            ISysCustomerTypeRepository sysCustomerTypeRepository,
            ISysCustomerGroupRepository sysCustomerGroupRepository,
            ISysCustomerGroupAccountRepository sysCustomerGroupAccountRepository,
            ISysLicenseRepository sysLicenseRepository,
            ISysFavMenuRepository sysFavMenuRepository,

            IInvestBranchRepository investBranchRepository,
            ISysCustomerRepository sysCustomerRepository,
            ISysCurrencyRepository sysCurrencyRepository,
            ISysExchangeRateRepository sysExchangeRateRepository,
            IUnitOfWork unitOfWork,
            ISysCustomerBranchRepository sysCustomerBranchRepository,
            ISysCitesRepository sysCitesRepository,
            ISysCustomerCoTypeRepository sysCustomerCoTypeRepository,
            ISysPoliciesProcedureRepository sysPoliciesProcedureRepository,
            ISysVatGroupRepository sysVatGroupRepository,
            ISysCustomerFileRepository sysCustomerFileRepository,
            ISysCustomerContactRepository sysCustomerContactRepository,
            ISysTemplateRepository sysTemplateRepository,
            ISysFormRepository sysFormRepository,

            ISysScreenInstalledRepository sysScreenInstalledRepository,
            ISysUserRepository sysUserRepository,

            IInvestEmployeeRepository investEmployeeRepository,
            ISysUserLogTimeRepository sysUserLogTimeRepository,
            ISysUserTypeRepository sysUserTypeRepository,
            ISysVersionRepository sysVersionRepository,
            ISysScreenWorkflowRepository sysScreenWorkflowRepository,
            ISysDynamicAttributeRepository sysDynamicAttributeRepository,
            IMonthDayRepository monthDayRepository,

            ISysNotificationsSettingRepository sysNotificationsSettingRepository,

            ISysActivityLogRepository sysActivityLogRepositor,
            ISysMailServerRepository sysMailServerRepository,
            ISysCalendarRepository sysCalendarRepository,
            ISysCountryRepository sysCountryRepository,
            ICrmEmailTemplateAttachRepository crmEmailTemplateAttachRepository,
            IStoredProceduresRepository storedProceduresRepository,
            IDbFunctionsRepository dbFunctionsRepository,
            IBcmNotificationRepository bcmNotificationRepository

            )
        {
            this.sysNotificationsSettingRepository = sysNotificationsSettingRepository;
            this.sysMailServerRepository = sysMailServerRepository;
            this.sysSystemRepository = sysSystemRepository;
            this.sysScreenRepository = sysScreenRepository;
            this.sysAnnouncementRepository = sysAnnouncementRepository;
            this.sysLookupDataRepository = sysLookupDataRepository;
            this.sysLookupCategoryRepository = sysLookupCategoryRepository;
            this.sysDepartmentRepository = sysDepartmentRepository;
            this.sysDepartmentCatagoryRepository = sysDepartmentCatagoryRepository;
            this.sysGroupRepository = sysGroupRepository;
            this.sysScreenPermissionRepository = sysScreenPermissionRepository;
            this.sysNotificationRepository = sysNotificationRepository;

            this.sysPropertyValueRepository = sysPropertyValueRepository;
            this.sysScreenPropertyRepository = sysScreenPropertyRepository;
            this.sysScreenPermissionPropertyRepository = sysScreenPermissionPropertyRepository;
            this.sysFileRepository = sysFileRepository;

            this.sysCustomerTypeRepository = sysCustomerTypeRepository;
            this.sysCustomerGroupRepository = sysCustomerGroupRepository;
            this.sysCustomerGroupAccountRepository = sysCustomerGroupAccountRepository;
            this.sysLicenseRepository = sysLicenseRepository;
            this.sysFavMenuRepository = sysFavMenuRepository;

            this.investBranchRepository = investBranchRepository;
            this.sysCustomerRepository = sysCustomerRepository;
            this.sysCurrencyRepository = sysCurrencyRepository;
            this.sysExchangeRateRepository = sysExchangeRateRepository;
            this.sysCitesRepository = sysCitesRepository;
            this.unitOfWork = unitOfWork;

            this.sysCustomerBranchRepository = sysCustomerBranchRepository;
            this.sysCustomerCoTypeRepository = sysCustomerCoTypeRepository;

            this.sysPoliciesProcedureRepository = sysPoliciesProcedureRepository;
            this.sysVatGroupRepository = sysVatGroupRepository;
            this.sysCustomerFileRepository = sysCustomerFileRepository;
            this.sysCustomerContactRepository = sysCustomerContactRepository;

            this.sysTemplateRepository = sysTemplateRepository;
            this.sysFormRepository = sysFormRepository;

            this.sysScreenInstalledRepository = sysScreenInstalledRepository;
            this.sysUserRepository = sysUserRepository;

            this.investEmployeeRepository = investEmployeeRepository;
            this.sysUserLogTimeRepository = sysUserLogTimeRepository;
            this.sysUserTypeRepository = sysUserTypeRepository;
            this.sysVersionRepository = sysVersionRepository;
            this.sysScreenWorkflowRepository = sysScreenWorkflowRepository;

            this.sysDynamicAttributeRepository = sysDynamicAttributeRepository;
            this.monthDayRepository = monthDayRepository;
            this.sysActivityLogRepository = sysActivityLogRepositor;
            this.sysCalendarRepository = sysCalendarRepository;
            this.sysCountryRepository = sysCountryRepository;
            this.crmEmailTemplateAttachRepository = crmEmailTemplateAttachRepository;
            this.storedProceduresRepository = storedProceduresRepository;
            this.dbFunctionsRepository = dbFunctionsRepository;
            this.bcmNotificationRepository = bcmNotificationRepository;
        }
        public ISysSystemRepository SysSystemRepository => sysSystemRepository;

        public ISysScreenRepository SysScreenRepository => sysScreenRepository;
        public ISysAnnouncementRepository SysAnnouncementRepository => sysAnnouncementRepository;
        public ISysLookupDataRepository SysLookupDataRepository => sysLookupDataRepository;
        public ISysLookupCategoryRepository SysLookupCategoryRepository => sysLookupCategoryRepository;

        public ISysDepartmentRepository SysDepartmentRepository => sysDepartmentRepository;
        public ISysDepartmentCatagoryRepository SysDepartmentCatagoryRepository => sysDepartmentCatagoryRepository;

        public IUnitOfWork UnitOfWork => unitOfWork;

        public ISysScreenPermissionRepository SysScreenPermissionRepository => sysScreenPermissionRepository;
        public ISysNotificationRepository SysNotificationRepository => sysNotificationRepository;

        public ISysPropertyValueRepository SysPropertyValueRepository => sysPropertyValueRepository;
        public ISysScreenPropertyRepository SysScreenPropertyRepository => sysScreenPropertyRepository;
        public ISysScreenPermissionPropertyRepository SysScreenPermissionPropertyRepository => sysScreenPermissionPropertyRepository;

        public ISysGroupRepository SysGroupRepository => sysGroupRepository;

        public ISysCustomerTypeRepository SysCustomerTypeRepository => sysCustomerTypeRepository;
        public ISysCustomerGroupRepository SysCustomerGroupRepository => sysCustomerGroupRepository;
        public ISysCustomerGroupAccountRepository SysCustomerGroupAccountRepository => sysCustomerGroupAccountRepository;
        public ISysLicenseRepository SysLicenseRepository => sysLicenseRepository;
        public ISysFavMenuRepository SysFavMenuRepository => sysFavMenuRepository;
        public ISysFileRepository SysFileRepository => sysFileRepository;

        public IInvestBranchRepository InvestBranchRepository => investBranchRepository;
        public ISysCustomerRepository SysCustomerRepository => sysCustomerRepository;
        public ISysCurrencyRepository SysCurrencyRepository => sysCurrencyRepository;
        public ISysExchangeRateRepository SysExchangeRateRepository => sysExchangeRateRepository;
        public ISysCustomerBranchRepository SysCustomerBranchRepository => sysCustomerBranchRepository;
        public ISysCitesRepository SysCitesRepository => sysCitesRepository;

        public ISysPoliciesProcedureRepository SysPoliciesProcedureRepository => sysPoliciesProcedureRepository;
        public ISysCustomerCoTypeRepository SysCustomerCoTypeRepository => sysCustomerCoTypeRepository;
        public ISysVatGroupRepository SysVatGroupRepository => sysVatGroupRepository;
        public ISysCustomerFileRepository SysCustomerFileRepository => sysCustomerFileRepository;
        public ISysCustomerContactRepository SysCustomerContactRepository => sysCustomerContactRepository;

        public ISysTemplateRepository SysTemplateRepository => sysTemplateRepository;
        public ISysFormRepository SysFormRepository => sysFormRepository;

        public ISysScreenInstalledRepository SysScreenInstalledRepository => sysScreenInstalledRepository;
        public ISysUserRepository SysUserRepository => sysUserRepository;

        public IInvestEmployeeRepository InvestEmployeeRepository => investEmployeeRepository;
        public ISysUserLogTimeRepository SysUserLogTimeRepository => sysUserLogTimeRepository;
        public ISysUserTypeRepository SysUserTypeRepository => sysUserTypeRepository;
        public ISysVersionRepository SysVersionRepository => sysVersionRepository;
        public ISysScreenWorkflowRepository SysScreenWorkflowRepository => sysScreenWorkflowRepository;

        public ISysDynamicAttributeRepository SysDynamicAttributeRepository => sysDynamicAttributeRepository;
        public IMonthDayRepository MonthDayRepository => monthDayRepository;


        public ISysNotificationsSettingRepository SysNotificationsSettingRepository => sysNotificationsSettingRepository;

        public ISysActivityLogRepository SysActivityLogRepository => sysActivityLogRepository;
        public ISysMailServerRepository SysMailServerRepository => sysMailServerRepository;

        public ISysCalendarRepository SysCalendarRepository => sysCalendarRepository;

        public ISysCountryRepository SysCountryRepository => sysCountryRepository;
        public ICrmEmailTemplateAttachRepository CrmEmailTemplateAttachRepository => crmEmailTemplateAttachRepository;

        public IStoredProceduresRepository StoredProceduresRepository => storedProceduresRepository;

        public IDbFunctionsRepository DbFunctionsRepository => dbFunctionsRepository;
    }
}
