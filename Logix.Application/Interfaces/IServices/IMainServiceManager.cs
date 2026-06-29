using Logix.Application.Interfaces.IServices.Main;

namespace Logix.Application.Interfaces.IServices
{
    public interface IMainServiceManager
    {
        ISysSystemService SysSystemService { get; }
        ISysScreenService SysScreenService { get; }
        ISysAnnouncementService SysAnnouncementService { get; }
      
        ISysLookupCategoryService SysLookupCategoryService { get; }


        ISysDepartmentCatagoryService SysDepartmentCatagoryService { get; }
        ISysScreenPermissionService SysScreenPermissionService { get; }
        ISysGroupService SysGroupService { get; }
        ISysNotificationService SysNotificationService { get; }

        ISysPropertyValueService SysPropertyValueService { get; }
        ISysScreenPropertyService SysScreenPropertyService { get; }
        ISysScreenPermissionPropertyService SysScreenPermissionPropertyService { get; }

        ISysCustomerTypeService SysCustomerTypeService { get; }
        ISysCustomerGroupService SysCustomerGroupService { get; }
        ISysCustomerGroupAccountService SysCustomerGroupAccountService { get; }
        ISysLicenseService SysLicenseService { get; }

        ISysFavMenuService SysFavMenuService { get; }


        ISysFileService SysFileService { get; }

        IInvestBranchService InvestBranchService { get; }
        ISysCurrencyService SysCurrencyService { get; }
        ISysExchangeRateService SysExchangeRateService { get; }
        ISysCustomerBranchService SysCustomerBranchService { get; }
        ISysCitesService SysCitesService { get; }
        ISysCustomerCoTypeService SysCustomerCoTypeService { get; }
        ISysPoliciesProcedureService SysPoliciesProcedureService { get; }
        ISysVatGroupService SysVatGroupService { get; }

        ISysTemplateService SysTemplateService { get; }

        ISysFormService SysFormService { get; }
        ISysCustomerFileService SysCustomerFileService { get; }
        ISysCustomerContactService SysCustomerContactService { get; }



        ISysScreenInstalledService SysScreenInstalledService { get; }



        ISysUserLogTimeService SysUserLogTimeService { get; }
        ISysVersionService SysVersionService { get; }
        ISysScreenWorkflowService SysScreenWorkflowService { get; }

        ISysDynamicAttributeService SysDynamicAttributeService { get; }
        IMonthDayService MonthDayService { get; }

        ISysUserService SysUserService { get; }

        ISysNotificationsSettingService SysNotificationsSettingService { get; }


        ISysActivityLogService SysActivityLogService { get; }
        ISysMailServerService SysMailServerService { get; }
        ISysCountryService SysCountryService { get; }
        ICrmEmailTemplateAttachService CrmEmailTemplateAttachService { get; }

    }
}
