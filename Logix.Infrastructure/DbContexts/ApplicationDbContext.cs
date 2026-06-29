using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Domain.Base;
using Logix.Domain.BCA;
using Logix.Domain.BCM.ATP;
using Logix.Domain.BCM.BCA;
using Logix.Domain.BCM.BCM_CR;
using Logix.Domain.BCM.BCP;
using Logix.Domain.BCM.BIA;
using Logix.Domain.BCM.CDI;
using Logix.Domain.BCM.CM;
using Logix.Domain.BCM.COP;
using Logix.Domain.BCM.Crises;
using Logix.Domain.BCM.Excersise;
using Logix.Domain.BCM.Exercises;
using Logix.Domain.BCM.Framework;
using Logix.Domain.BCM.FRP;
using Logix.Domain.BCM.IAP;
using Logix.Domain.BCM.ITDRP;
using Logix.Domain.BCM.Main;
using Logix.Domain.BCM.MTX;
using Logix.Domain.BCM.OCP;
using Logix.Domain.BCM.Pro;
using Logix.Domain.BCM.Risk;
using Logix.Domain.BCM.WCP;

using Logix.Domain.Main;

using Logix.Domain.RPT;
using Logix.Domain.WA;
using Logix.Domain.WF;
using Logix.Domain.WH;
using Logix.Infrastructure.EntityConfigurations.BCA;
using Logix.Infrastructure.EntityConfigurations.BCM.ATP;
using Logix.Infrastructure.EntityConfigurations.BCM.BCP;
using Logix.Infrastructure.EntityConfigurations.BCM.BIA;
using Logix.Infrastructure.EntityConfigurations.BCM.CDI;
using Logix.Infrastructure.EntityConfigurations.BCM.CM;
using Logix.Infrastructure.EntityConfigurations.BCM.COP;
using Logix.Infrastructure.EntityConfigurations.BCM.CR;
using Logix.Infrastructure.EntityConfigurations.BCM.Crises;
using Logix.Infrastructure.EntityConfigurations.BCM.Exercises;
using Logix.Infrastructure.EntityConfigurations.BCM.Framework;
using Logix.Infrastructure.EntityConfigurations.BCM.FRP;
using Logix.Infrastructure.EntityConfigurations.BCM.IAP;
using Logix.Infrastructure.EntityConfigurations.BCM.ITDRP;
using Logix.Infrastructure.EntityConfigurations.BCM.Main;
using Logix.Infrastructure.EntityConfigurations.BCM.MTX;
using Logix.Infrastructure.EntityConfigurations.BCM.Pro;
using Logix.Infrastructure.EntityConfigurations.BCM.Risk;
using Logix.Infrastructure.EntityConfigurations.BCM.WCP;
using Logix.Infrastructure.EntityConfigurations.Main;
using Logix.Infrastructure.EntityConfigurations.WH;
using Logix.Infrastructure.Seeding;
using Microsoft.EntityFrameworkCore;


namespace Logix.Infrastructure.DbContexts
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        private readonly ISessionHelper session;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ISessionHelper session) : base(options)
        {
            this.session = session;
        }


        /*   Each region is for one system entities   */

        #region ============ Main ===========================================================================
        public DbSet<SysCalendar> SysCalendars { get; private set; }
        public DbSet<SysNotificationsSetting> SysNotificationsSettings { get; private set; }
        public DbSet<SysNotificationsSettingVw> SysNotificationsSettingVws { get; private set; }
        public DbSet<SysSystem> SysSystems { get; private set; }
        public DbSet<SysScreen> SysScreens { get; private set; }
        public DbSet<SysAnnouncement> SysAnnouncements { get; private set; }
        public DbSet<SysAnnouncementVw> SysAnnouncementVws { get; private set; }
        public DbSet<SysAnnouncementLocationVw> SysAnnouncementLocationVws { get; private set; }
        public DbSet<SysLookupCategory> SysLookupCategories { get; private set; }
        public DbSet<SysLookupData> SysLookupData { get; private set; }
        public DbSet<SysLookupDataVw> SysLookupDataVws { get; private set; }
        public DbSet<SysDepartment> SysDepartments { get; private set; }
        public DbSet<SysDepartmentVw> SysDepartmentVws { get; private set; }
        public DbSet<SysDepartmentCatagory> SysDepartmentCatagories { get; private set; }
        public DbSet<SysGroup> SysGroups { get; private set; }
        public DbSet<SysGroupVw> SysGroupVw { get; private set; }
        public DbSet<SysScreenPermission> SysScreenPermissions { get; private set; }
        public DbSet<SysScreenPermissionVw> SysScreenPermissionVws { get; private set; }
        public DbSet<MainListDto> MainListDtos { get; private set; }
        //public DbSet<HrEmployeeCostReportDto> HrEmployeeCostReportDtos { get; private set; }
        public DbSet<SubListDto> SubListDtos { get; private set; }
        public DbSet<SysBranchVw> SysBranchVws { get; private set; }
        public DbSet<SysNotification> SysNotifications { get; private set; }
        public DbSet<SysProperty> SysProperties { get; private set; }
        public DbSet<SysPropertiesVw> SysPropertiesVws { get; private set; }
        public DbSet<SysPropertyValue> SysPropertyValues { get; private set; }
        public DbSet<SysPropertyValuesVw> SysPropertyValuesVws { get; private set; }
        public DbSet<SysScreenProperty> SysScreenProperties { get; private set; }
        public DbSet<SysScreenPermissionProperty> SysScreenPermissionProperties { get; private set; }
        public DbSet<SysScreenPermissionPropertiesVw> SysScreenPermissionPropertiesVws { get; private set; }

        public DbSet<SysCustomerType> SysCustomerTypes { get; private set; }
        public DbSet<SysCustomerGroup> SysCustomerGroups { get; private set; }
        public DbSet<SysCustomerGroupAccount> SysCustomerGroupAccounts { get; private set; }
        public DbSet<SysCustomerGroupAccountsVw> SysCustomerGroupAccountsVws { get; private set; }
        public DbSet<SysLicense> SysLicenses { get; private set; }
        public DbSet<SysLicensesVw> SysLicensesVws { get; private set; }
        public DbSet<SysFavMenu> SysFavMenus { get; private set; }
        public DbSet<SysFile> SysFiles { get; private set; }
        public DbSet<SysCustomer> SysCustomer { get; private set; }

        public DbSet<InvestBranch> InvestBranches { get; set; } = null!;
        public DbSet<InvestBranchVw> InvestBranceshVws { get; set; } = null!;
        public DbSet<SysCurrency> SysCurrency { get; private set; } = null!;
        public DbSet<SysCurrencyListVw> SysCurrencyListVws { get; private set; } = null!;

        public DbSet<SysExchangeRate> SysExchangeRates { get; private set; } = null!;
        public DbSet<SysExchangeRateVw> SysExchangeRatesVws { get; private set; } = null!;
        public DbSet<SysExchangeRateListVW> SysExchangeRateListsVws { get; private set; } = null!;

        public DbSet<SysUser> SysUsers { get; private set; }
        public DbSet<SysUserVw> SysUserVws { get; private set; }
        public DbSet<SysScreenInstalled> SysScreenInstalleds { get; private set; }
        public DbSet<SysScreenInstalledVw> SysScreenInstalledVws { get; private set; }

        public DbSet<SysTasksVw> SysTasksVws { get; private set; }

        public DbSet<SysCustomerBranch> SysCustomerBranches { get; private set; }
        public DbSet<SysCustomerBranchVw> SysCustomerBranchVws { get; private set; }
        public DbSet<SysCites> SysCites { get; private set; }
        public DbSet<SysCustomerCoType> SysCustomerCoTypes { get; private set; }

        public DbSet<SysPoliciesProcedure> SysPoliciesProcedures { get; private set; }
        public DbSet<SysPoliciesProceduresVw> SysPoliciesProceduresVws { get; private set; }
        public DbSet<SysVatGroup> SysVatGroups { get; private set; }
        public DbSet<SysCustomerVw> SysCustomerVws { get; private set; }

        public DbSet<SysCustomerContact> SysCustomerContacts { get; private set; }
        public DbSet<SysCustomerContactVw> SysCustomerContactVws { get; private set; }
        public DbSet<SysCustomerFile> SysCustomerFiles { get; private set; }
        public DbSet<SysCustomerFilesVw> SysCustomerFilesVws { get; private set; }

        public DbSet<SysTemplate> SysTemplates { get; private set; }
        public DbSet<SysTemplateVw> SysTemplateVws { get; private set; }
        public DbSet<SysForm> SysForms { get; private set; }
        public DbSet<SysFormsVw> SysFormsVws { get; private set; }

        public DbSet<SysSettingExport> SysSettingExports { get; private set; }
        public DbSet<SysSettingExportVw> SysSettingExportVws { get; private set; }

        public DbSet<SysActivityLog> SysActivityLogs { get; private set; }
        public DbSet<SysActivityLogVw> SysActivityLogVws { get; private set; }

        public DbSet<Domain.Main.InvestEmployee> InvestEmployees { get; private set; }
        public DbSet<InvestEmployeeVvw> InvestEmployeeVvws { get; private set; }
        public DbSet<SysUserLogTime> SysUserLogTimes { get; private set; }
        public DbSet<SysUserLogTimeVw> SysUserLogTimeVws { get; private set; }

        public DbSet<SysUserTracking> SysUserTrackings { get; private set; }
        public DbSet<SysUserTrackingVw> SysUserTrackingVws { get; private set; }

        public DbSet<SysUserType> SysUserTypes { get; private set; }
        public DbSet<SysVersion> SysVersions { get; private set; }

        public DbSet<SysDynamicAttribute> SysDynamicAttributes { get; private set; }
        public DbSet<SysDynamicAttributesVw> SysDynamicAttributesVws { get; private set; }
        public DbSet<SysDynamicAttributeDataType> SysDynamicAttributeDataTypes { get; private set; }
        public DbSet<SysScreenVw> SysScreenVws { get; private set; }
        public DbSet<SysVatGroupVw> SysVatGroupVws { get; private set; }
        public DbSet<MonthDay> MonthDays { get; private set; }
        public DbSet<SysMailServer> SysMailServer { get; private set; }
        public DbSet<SysCountry> SysCountrys { get; private set; }
        public DbSet<SysCountryVw> SysCountryVws { get; private set; }
        public DbSet<CrmEmailTemplateAttach> CrmEmailTemplateAttachs { get; private set; }


        #endregion ------------------ End Main ---------------------------------------------------------------
        

        #region ============ RPT ==================
        public DbSet<RptReport> RptReports { get; private set; }
        public DbSet<RptCustomReport> RptCustomReports { get; private set; }
        #endregion --------- End RPT ----------------


        #region ============ WhatsApp ==============================================================================
        public DbSet<WaWhatsappSetting> WaWhatsappSettings { get; private set; }
        public DbSet<WaTemplateMessageValue> WaTemplateMessageValues { get; }
        public DbSet<WaTemplateMessage> WaTemplateMessages { get; }
        public DbSet<WaDirectMessage> WaDirectMessages { get; }
        #endregion --------- End WhatsApp --------------------------------------------------------------------------

       

        #region ========WF========================================================
        public DbSet<WfAppGroup> WfAppGroups { get; private set; }
        public DbSet<WfAppGroupsVw> WfAppGroupsVws { get; private set; }

        public DbSet<WfAppType> WfAppTypes { get; private set; }
        public DbSet<WfAppTypeVw> WfAppTypeVws { get; private set; }

        public DbSet<WfLookUpCatagory> WfLookUpCatagories { get; private set; }
        public DbSet<WfAppTypeTable> WfAppTypeTables { get; private set; }
        public DbSet<WfStepsTransactionsVw> WfStepsTransactionsVws { get; private set; }
        public DbSet<WfStepsTransaction> WfStepsTransactions { get; private set; }

        public DbSet<WfStepsVw> WfStepsVws { get; private set; }
        public DbSet<WfStep> WfSteps { get; private set; }
        public DbSet<WfApplication> WfApplications { get; private set; }
        public DbSet<WfApplicationsStatus> WfApplicationsStatuss { get; private set; }
        public DbSet<WfApplicationsStatusVw> WfApplicationsStatusVws { get; private set; }
        public DbSet<WfApplicationsVw> WfApplicationsVws { get; private set; }
        public DbSet<WfDynamicValue> WfDynamicValues { get; private set; }
        public DbSet<WfStatus> WfStatuss { get; private set; }
        public DbSet<WfStepsNotification> WfStepsNotifications { get; private set; }


        #endregion

    

        #region ======= WH ========================

        public DbSet<WhUnit> WhUnits { get; private set; }
        public DbSet<WhInventory> WhInventorys { get; private set; }
        public DbSet<WhItem> WhItems { get; private set; }
        public DbSet<WhInventoriesDetaile> WhInventoriesDetailes { get; private set; }
        public DbSet<WhTransactionsType> WhTransactionsTypes { get; private set; }
        public DbSet<WhItemTemplate> WhItemTemplates { get; private set; }

        #endregion ======= WH ======================== 


        #region =============== BCM ===========================

        #region =============== Main ===========================

        public DbSet<BcmNotification> BcmNotifications { get; private set; }
        public DbSet<BcmSkill> BcmSkills { get; private set; }
        public DbSet<BcmPosition> BcmPositions { get; private set; }
        public DbSet<BcmPlansType> BcmPlansTypes { get; private set; }
        public DbSet<BcmContact> BcmContacts { get; private set; }
        public DbSet<BcmVendor> BcmVendors { get; private set; }
        public DbSet<BcmVendorServicing> BcmVendorServicings { get; private set; }
        public DbSet<BcmVendorVendorServicing> BcmVendorVendorServicings { get; private set; }
        public DbSet<BcmApplication> BcmApplications { get; private set; }
        public DbSet<BcmApplicationDependency> BcmApplicationDependencies { get; private set; }
        public DbSet<BcmApplicationContact> BcmApplicationContacts { get; private set; }
        public DbSet<BcmApplicationDepartment> BcmApplicationDepartments { get; private set; }
        public DbSet<BcmApplicationProActivity> BcmApplicationProActivities { get; private set; }
        public DbSet<BcmApplicationDocument> BcmApplicationDocuments { get; private set; }
        public DbSet<BcmLocation> BcmLocations { get; private set; }

        public DbSet<BcmAsset> BcmAssets { get; private set; }
        public DbSet<BcmAssetLocation> BcmAssetLocations { get; private set; }
        public DbSet<BcmAssetEmployee> BcmAssetEmployees { get; private set; }
        public DbSet<BcmAssetFile> BcmAssetFiles { get; private set; }
        public DbSet<BcmDocument> BcmDocuments { get; private set; }
        public DbSet<BcmDocumentAuthor> BcmDocumentAuthors { get; private set; }
        public DbSet<BcmDocumentApprover> BcmDocumentApprovers { get; private set; }
        public DbSet<BcmDocumentReviewer> BcmDocumentReviewers { get; private set; }

        public DbSet<BcmLookupCategory> BcmLookupCategories { get; private set; }
        public DbSet<BcmLookupData> BcmLookupData { get; private set; }
        public DbSet<BcmPlans> BcmPlans { get; private set; }
        public DbSet<BcmPlansVw> BcmPlansVw { get; private set; }
        #endregion

        #region =============== Framework ===========================
        public DbSet<BcmDepartment> BcmDepartments { get; private set; }
        public DbSet<BcmPolicy> BcmPolicies { get; private set; }
        public DbSet<BcmPolicyRequirement> BcmPolicyRequirements { get; private set; }
        public DbSet<BcmPolicyObjective> BcmPolicyObjectives { get; private set; }
        public DbSet<BcmObjectiveMeasure> BcmObjectiveMeasures { get; private set; }
        public DbSet<BcmObjectiveMeasureDepartment> BcmObjectiveMeasureDepartments { get; private set; }
        public DbSet<BcmCommittee> BcmCommittees { get; private set; }
        public DbSet<BcmCommitteeMeeting> BcmCommitteeMeetings { get; private set; }
        public DbSet<BcmCommitteeMeetingAgenda> BcmCommitteeMeetingAgendas { get; private set; }
        public DbSet<BcmCommitteeMeetingTopic> BcmCommitteeMeetingTopics { get; private set; }
        public DbSet<BcmCommitteeMeetingResolution> BcmCommitteeMeetingResolutions { get; private set; }
        public DbSet<BcmCommitteeMember> BcmCommitteeMembers { get; private set; }
        public DbSet<BcmCommitteeMeetingMember> BcmCommitteeMeetingMembers { get; private set; }
        public DbSet<BcmCommitteeMeetingMinute> BcmCommitteeMeetingMinutes { get; private set; }
        public DbSet<BcmEmployee> BcmEmployees { get; private set; }
        public DbSet<BcmEmployeeSkill> BcmEmployeeSkills { get; private set; }
        public DbSet<BcmEmployeePosition> BcmEmployeePositions { get; private set; }
        public DbSet<BcmReturnChecklist> BcmReturnChecklists { get; private set; }
        public DbSet<BcmTeam> BcmTeams { get; private set; }
        public DbSet<BcmTeamPosition> BcmTeamPositions { get; private set; }
        public DbSet<BcmRecoveryProcedureMatrix> BcmRecoveryProcedureMatrixs { get; private set; }
        public DbSet<BcmRecoveryProcedureMatrixDetail> BcmRecoveryProcedureMatrixDetails { get; private set; }
        public DbSet<BcmFunction> BcmFunctions { get; private set; }
        public DbSet<BcmFunctionDepartment> BcmFunctionDepartments { get; private set; }
        public DbSet<BcmITServiceApp> BcmITServiceApps { get; private set; }
        public DbSet<BcmITServiceAppDepartment> BcmITServiceAppDepartments { get; private set; }

        #endregion

        #region =============== Activity ===========================
        public DbSet<BcmProActivity> BcmProActivities { get; private set; }
        public DbSet<BcmProActivityOwner> BcmProActivityOwners { get; private set; }
        public DbSet<BcmProActivityPersonsInvolve> BcmProActivityPersonsInvolves { get; private set; }
        #endregion



        #region ============ FRP =========================

        public DbSet<BcmFrpInternalDependency> BcmFrpInternalDependencies { get; private set; }
        public DbSet<BcmFrpInternalDependencyVw> BcmFrpInternalDependencyVw { get; private set; }
        public DbSet<BcmFrpRecoveryLocation> BcmFrpRecoveryLocations { get; private set; }
        public DbSet<BcmFrpRecoveryLocationsVw> BcmFrpRecoveryLocationsVw { get; private set; }
        public DbSet<BcmFrpRegulatoryReport> BcmFrpRegulatoryReports { get; private set; }
        public DbSet<BcmFrpResourcesRequired> BcmFrpResourcesRequireds { get; private set; }
        public DbSet<BcmFrpResourcesRequiredVw> BcmFrpResourcesRequiredVw { get; private set; }
        public DbSet<BcmFrpReuqiredDocument> BcmFrpReuqiredDocuments { get; private set; }
        public DbSet<BcmFrpReuqiredDocumentsVw> BcmFrpReuqiredDocumentsVw { get; private set; }
        public DbSet<BcmFrpScenarioActivity> BcmFrpScenarioActivities { get; private set; }
        public DbSet<BcmFrpScenarioActivitiesVw> BcmFrpScenarioActivitiesVws { get; private set; }
        public DbSet<BcmFrpRecoveryScenario> BcmFrpRecoveryScenarios { get; private set; }
        public DbSet<BcmFrpRecoveryScenariosVw> BcmFrpRecoveryScenariosVws { get; private set; }
        public DbSet<BcmFrpRecordsFile> BcmFrpRecordsFiles { get; private set; }
        public DbSet<BcmFrpRecordsFilesVw> BcmFrpRecordsFilesVw { get; private set; }

        public DbSet<BcmFrpPreRequisiteChecklist> BcmFrpPreRequisiteChecklists { get; }
        public DbSet<BcmFrpPreRequisiteChecklistVw> BcmFrpPreRequisiteChecklistVw { get; }
        public DbSet<BcmFrpRelatedFunction> BcmFrpRelatedFunctions { get; }
        public DbSet<BcmFrpRelatedFunctionsVw> BcmFrpRelatedFunctionsVws { get; }
        public DbSet<BcmFrpRecoveryTeam> BcmFrpRecoveryTeams { get; }
        public DbSet<BcmFrpRecoveryTeamsVw> BcmFrpRecoveryTeamsVw { get; }
        public DbSet<BcmFrpExternalDependency> BcmFrpExternalDependencies { get; }
        public DbSet<BcmFrpExternalDependencyVw> BcmFrpExternalDependencyVw { get; }
        public DbSet<BcmFrpFunctionProcess> BcmFrpFunctionProcesses { get; }
        public DbSet<BcmFrpFunctionProcessVw> BcmFrpFunctionProcessVws { get; }
        public DbSet<BcmFrpRecoverPlan> BcmFrpRecoverPlans { get; }
        public DbSet<BcmFrpRecoverPlanVw> BcmFrpRecoverPlanVw { get; }
        public DbSet<BcmFrpInternalContactList> BcmFrpInternalContactLists { get; }
        public DbSet<BcmFrpExternalContactList> BcmFrpExternalContactLists { get; }
        public DbSet<BcmFrpFunctionsContact> BcmFrpFunctionsContacts { get; }
        public DbSet<BcmFrpResource> BcmFrpResources { get; }
        public DbSet<BcmFrpExternalContactListVw> BcmFrpExternalContactListVw { get; }
        public DbSet<BcmFrpInternalContactListVw> BcmFrpInternalContactListVw { get; }
        public DbSet<BcmFrpFunctionsContactVw> BcmFrpFunctionsContactVw { get; }






        #endregion



        #region =============== BIA ===========================
        public DbSet<BcmBiaAssessment> BcmBiaAssessments { get; private set; }
        public DbSet<BcmBiaPeriodImpact> BcmBiaPeriodImpacts { get; private set; }
        public DbSet<BcmBiaImpactPeriod> BcmBiaImpactPeriods { get; private set; }
        public DbSet<BcmBiaImpactCriteria> BcmBiaImpactCriterias { get; private set; }
        public DbSet<BcmBiaImpact> BcmBiaImpacts { get; private set; }
        public DbSet<BcmBiaDependency> BcmBiaDependencies { get; private set; }
        public DbSet<BcmBiaOtherDependency> BcmBiaOtherDependencies { get; private set; }
        public DbSet<BcmBiaDependencyOwner> BcmBiaDependencyOwners { get; private set; }
        public DbSet<BcmBiaBFCategory> BcmBiaBFCategories { get; private set; }
        public DbSet<BcmBiaBFOption> BcmBiaBFOptions { get; private set; }
        public DbSet<BcmBiaBFOptionDetail> BcmBiaBFOptionDetails { get; private set; }
        public DbSet<BcmBiaMMR> BcmBiaMMRs { get; private set; }
        public DbSet<BcmBiaRPO> BcmBiaRPOs { get; private set; }
        public DbSet<BcmBiaResourcesRequired> BcmBiaResourcesRequireds { get; private set; }
        public DbSet<BcmBiaInterRelatedActivity> BcmBiaInterRelatedActivities { get; private set; }
        public DbSet<BcmBiaProcessDependency> BcmBiaProcessDependencies { get; private set; }
        public DbSet<BcmBiaLocationDependency> BcmBiaLocationDependencies { get; private set; }
        public DbSet<BcmBiaCompletionHistory> BcmBiaCompletionHistories { get; private set; }
        public DbSet<BcmBiaApproval> BcmBiaApprovals { get; private set; }
        public DbSet<BcmBiaReviewer> BcmBiaReviewers { get; private set; }
        public DbSet<BcmBiaAuthor> BcmBiaAuthors { get; private set; }
        public DbSet<BcmBiaReference> BcmBiaReferences { get; private set; }

        #endregion

        #region =============== BCP ===========================
        public DbSet<BcmBcpPlan> BcmBcpPlans { get; private set; }
        public DbSet<BcmBcpPlanReviewer> BcmBcpPlanReviewers { get; private set; }
        public DbSet<BcmBcpPlanAuthor> BcmBcpPlanAuthors { get; private set; }
        public DbSet<BcmBcpPlanDocument> BcmBcpPlanDocuments { get; private set; }
        public DbSet<BcmBcpPlanLocation> BcmBcpPlanLocations { get; private set; }
        public DbSet<BcmBcpRole> BcmBcpRoles { get; private set; }
        public DbSet<BcmBcpRecoveryActivity> BcmBcpRecoveryActivities { get; private set; }
        public DbSet<BcmBcpRecoveryActivityPlan> BcmBcpRecoveryActivityPlans { get; private set; }
        public DbSet<BcmBcpCommunicationChannelType> BcmBcpCommunicationChannelTypes { get; private set; }
        public DbSet<BcmBcpResponsiblePartyType> BcmBcpResponsiblePartyTypes { get; private set; }
        public DbSet<BcmBcpScopeType> BcmBcpScopeTypes { get; private set; }
        public DbSet<BcmBcpPlanCommunicationChannel> BcmBcpPlanCommunicationChannels { get; private set; }
        public DbSet<BcmBcpRecoveryActivityStep> BcmBcpRecoveryActivitySteps { get; private set; }
        public DbSet<BcmBcpRecoveryStepTeam> BcmBcpRecoveryStepTeams { get; private set; }
        public DbSet<BcmBcpSupportingDocument> BcmBcpSupportingDocuments { get; private set; }
        public DbSet<BcmBcpInitialResponse> BcmBcpInitialResponses { get; private set; }
        public DbSet<BcmBcpResponsibleParty> BcmBcpResponsiblePartys { get; private set; }
        public DbSet<BcmBcpScope> BcmBcpScopes { get; private set; }
        public DbSet<BcmBcpCommunicationplan> BcmBcpCommunicationplans { get; private set; }
        public DbSet<BcmBcpTargetAudinace> BcmBcpTargetAudinaces { get; private set; }
        public DbSet<BcmBcpInternalBcmcontact> BcmBcpInternalBcmcontacts { get; private set; }
        public DbSet<BcmBcpVendorContact> BcmBcpVendorContacts { get; private set; }
        public DbSet<BcmBcpBcpotherContact> BcmBcpBcpotherContacts { get; private set; }
        public DbSet<BcmBcpRelatedExcersise> BcmBcpRelatedExcersises { get; private set; }
        public DbSet<BcmBcpRelatedPlan> BcmBcpRelatedPlans { get; private set; }
        public DbSet<BcmBcpReturnChecklistDetail> BcmBcpReturnChecklistDetails { get; private set; }
        public DbSet<BcmBcpReturnChecklist> BcmBcpReturnChecklists { get; private set; }
        public DbSet<BcmBcpCommunicationChannelsMode> BcmBcpCommunicationChannelsModes { get; private set; }
        public DbSet<BcmBcpCommunicationChannelsModesVw> BcmBcpCommunicationChannelsModesVw { get; private set; }
        public DbSet<BcmBcpInternalBcmcontactVw> BcmBcpInternalBcmcontactVw { get; private set; }
        public DbSet<BcmBcpRecoveryActivityPlansVw> BcmBcpRecoveryActivityPlansVw { get; private set; }
        public DbSet<BcmBcpRecoveryActivityStepsVw> BcmBcpRecoveryActivityStepsVw { get; private set; }
        public DbSet<BcmBcpRecoveryStepTeamsVw> BcmBcpRecoveryStepTeamsVw { get; private set; }
        public DbSet<BcmBcpRelatedExcersiseVw> BcmBcpRelatedExcersiseVw { get; private set; }
        public DbSet<BcmBcpRelatedPlansVw> BcmBcpRelatedPlansVw { get; private set; }
        public DbSet<BcmBcpSupportingDocumentsVw> BcmBcpSupportingDocumentsVw { get; private set; }
        public DbSet<BcmBcpTargetAudinaceVw> BcmBcpTargetAudinaceVw { get; private set; }
        public DbSet<BcmBcpVendorContactVw> BcmBcpVendorContactVw { get; private set; }
        public DbSet<BcmBcpResponsiblePartiesVw> BcmBcpResponsiblePartiesVw { get; private set; }
        public DbSet<BcmBcpEmergencyContact> BcmBcpEmergencyContacts { get; private set; }
        public DbSet<BcmBcpScopeApp> BcmBcpScopeApps { get; private set; }
        public DbSet<BcmBcpScopePro> BcmBcpScopePros { get; private set; }
        public DbSet<BcmBcpScopeServ> BcmBcpScopeServs { get; private set; }
        public DbSet<BcmBcpScopeVendor> BcmBcpScopeVendors { get; private set; }
        public DbSet<BcmBcpScopeAppVw> BcmBcpScopeAppVw { get; private set; }
        public DbSet<BcmBcpScopeProVw> BcmBcpScopeProVw { get; private set; }
        public DbSet<BcmBcpScopeServVw> BcmBcpScopeServVw { get; private set; }
        public DbSet<BcmBcpScopeVendorVw> BcmBcpScopeVendorVw { get; private set; }

        #endregion

        #region =============== CR ===============================
        public DbSet<BcmCrThreatsScenario> BcmCrThreatsScenarios { get; private set; }
        public DbSet<BcmCrThreatsClass> BcmCrThreatsClasses { get; private set; }
        public DbSet<BcmCrThreat> BcmCrThreats { get; private set; }
        public DbSet<BcmCrImpactsLookUp> BcmCrImpactsLookUps { get; private set; }
        public DbSet<BcmCrLikelyHoodLookUp> BcmCrLikelyHoodLookUps { get; private set; }
        public DbSet<BcmCrThreatsRiskAssessment> BcmCrThreatsRiskAssessments { get; private set; }
        public DbSet<BcmCrThreatsRiskAssessmentVw> BcmCrThreatsRiskAssessmentVws { get; private set; }
        public DbSet<BcmCrThreatsPlan> BcmCrThreatsPlans { get; private set; }
        public DbSet<BcmCrThreatsPlansVw> BcmCrThreatsPlansVws { get; private set; }
        public DbSet<BcmTeamType> BcmTeamTypes { get; private set; }
        public DbSet<BcmCrCrisisResponsePlan> BcmCrCrisisResponsePlans { get; private set; }
        public DbSet<BcmCrCrisesResponseTeam> BcmCrCrisesResponseTeams { get; private set; }
        public DbSet<BcmCrCrisesResponseTeamVw> BcmCrCrisesResponseTeamVws { get; private set; }

        public DbSet<BcmTeamMember> BcmTeamMembers { get; private set; }
        public DbSet<BcmTeamMemberVw> BcmTeamMemberVws { get; private set; }
        public DbSet<BcmTeamMembersRole> BcmTeamMembersRoles { get; private set; }
        public DbSet<BcmTeamContact> BcmTeamContacts { get; private set; }
        public DbSet<BcmTeamContactVw> BcmTeamContactVws { get; private set; }
        public DbSet<BcmCrEmergencyContact> BcmCrEmergencyContacts { get; private set; }
        public DbSet<BcmCrEmergencyContactVw> BcmCrEmergencyContactVws { get; private set; }
        public DbSet<BcmCrResponseMeasure> BcmCrResponseMeasures { get; private set; }
        public DbSet<BcmCrResponseMeasuresVw> BcmCrResponseMeasuresVws { get; private set; }
        public DbSet<BcmCrPlanRecomendedFirstAid> BcmCrPlanRecomendedFirstAids { get; private set; }
        public DbSet<BcmCrPlanRecomendedFirstAidVw> BcmCrPlanRecomendedFirstAidVws { get; private set; }
        public DbSet<BcmCrPlanMap> BcmCrPlanMaps { get; private set; }
        public DbSet<BcmCrPlanMapsVw> BcmCrPlanMapsVws { get; private set; }
        public DbSet<BcmCrPlanAdditionDocSource> BcmCrPlanAdditionDocSources { get; private set; }
        public DbSet<BcmCrPlanAdditionDocSourcesVw> BcmCrPlanAdditionDocSourcesVws { get; private set; }

        public DbSet<BcmCrThreatVw> BcmCrThreatVws { get; private set; }

      



        #endregion

        #region =============== Crises ===========================

        public DbSet<BcmCmpAssetType> BcmCmpAssetTypes { get; private set; }

        public DbSet<BcmCmpCommunicationChannelsTargetAudianceType> BcmCmpCommunicationChannelsTargetAudianceTypes { get; private set; }
        public DbSet<BcmCmpCriseType> BcmCmpCriseTypes { get; private set; }

        public DbSet<BcmCmpCriseEvent> BcmCmpCriseEvents { get; private set; }

        public DbSet<BcmCmpCasue> BcmCmpCasues { get; private set; }
        public DbSet<BcmCmpBcmCmpCasueVw> BcmCmpBcmCmpCasueVw { get; private set; }

        public DbSet<BcmCmpCriseEventVw> BcmCmpCriseEventVws { get; private set; }

        public DbSet<BcmCmpImpcatedLocationsByEvent> BcmCmpImpcatedLocationsByEvents { get; private set; }

        public DbSet<BcmCmpImpcatedLocationsByEventVw> BcmCmpImpcatedLocationsByEventVws { get; private set; }

        public DbSet<BcmCmpImpcatedProcessesByEvent> BcmCmpImpcatedProcessesByEvents { get; private set; }

        public DbSet<BcmCmpImpcatedProcessesByEventVw> BcmCmpImpcatedProcessesByEventVws { get; private set; }
        public DbSet<BcmCmpImpcatedEmpByEventVw> BcmCmpImpcatedEmpByEventVws { get; private set; }
        public DbSet<BcmCmpImpcatedEmpByEvent> BcmCmpImpcatedEmpByEvents { get; private set; }

        public DbSet<BcmCmpCrisisManagementPlan> BcmCmpCrisisManagementPlans { get; private set; }

        public DbSet<BcmCmpCrisisManagementPlanVw> BcmCmpCrisisManagementPlanVws { get; private set; }
        public DbSet<BcmCmpImpcatedVendorsByEvent> BcmCmpImpcatedVendorsByEvents { get; private set; }

        public DbSet<BcmCmpImpcatedVendorsByEventVw> BcmCmpImpcatedVendorsByEventVws { get; private set; }
        public DbSet<BcmCmpCrisesEventTeam> BcmCmpCrisesEventTeams { get; private set; }
        public DbSet<BcmCmpCrisesEventTeamVw> BcmCmpCrisesEventTeamVws { get; private set; }

        public DbSet<BcmCmpPlanTeam> BcmCmpPlanTeams { get; private set; }

        public DbSet<BcmCmpPlanTeamVw> BcmCmpPlanTeamVws { get; private set; }

        public DbSet<BcmCmpDamageAssetAssessment> BcmCmpDamageAssetAssessments { get; private set; }

        public DbSet<BcmCmpDamageAssetAssessmentVw> BcmCmpDamageAssetAssessmentVws { get; private set; }
        public DbSet<BcmCmpCommandCenter> BcmCmpCommandCenters { get; private set; }

        public DbSet<BcmCmpCommandCenterVw> BcmCmpCommandCenterVws { get; private set; }

        public DbSet<BcmCmpCommandCenterPland> BcmCmpCommandCenterPlands { get; private set; }
        public DbSet<BcmCmpCommandCenterPlandVw> BcmCmpCommandCenterPlandVws { get; private set; }

        public DbSet<BcmCmpCommunicationChannel> BcmCmpCommunicationChannels { get; private set; }
        public DbSet<BcmCmpCommunicationChannelsVw> BcmCmpCommunicationChannelsVws { get; private set; }

        public DbSet<BcmCmpRelatedComuncationPlan> BcmCmpRelatedComuncationPlans { get; private set; }

        public DbSet<BcmCmpRelatedPlanVw> BcmCmpRelatedPlanVws { get; private set; }

        public DbSet<BcmCmpQualitativeAssessmentCheckList> BcmCmpQualitativeAssessmentCheckLists { get; private set; }

        public DbSet<BcmCmpQualitativeAssessmentCheckListVw> BcmCmpQualitativeAssessmentCheckListVws { get; private set; }

        public DbSet<BcmCmpQualitativeAssessmentCheckListItem> BcmCmpQualitativeAssessmentCheckListItem { get; private set; }

        public DbSet<BcmCmpExternalVendorCommuncation> BcmCmpExternalVendorCommuncations { get; private set; }

        public DbSet<BcmCmpExternalVendorCommuncationVw> BcmCmpExternalVendorCommuncationVws { get; private set; }
        public DbSet<BcmCmpCrisesImproveRecomendation> BcmCmpCrisesImproveRecomendations { get; private set; }
        public DbSet<BcmCmpCrisesImproveRecomendationVw> BcmCmpCrisesImproveRecomendationVws { get; private set; }
        public DbSet<BcmCmpSetupCommandCenter> BcmCmpSetupCommandCenters { get; private set; }
        public DbSet<BcmCmpSetupCommandCenterVw> BcmCmpSetupCommandCenterVws { get; private set; }
        public DbSet<BcmCmpTestsExercise> BcmCmpTestsExercises { get; private set; }
        public DbSet<BcmCmpTestsExercisesVw> BcmCmpTestsExercisesVws { get; private set; }
        public DbSet<BcmCmpImpcatedApplication> BcmCmpImpcatedApplications { get; private set; }
        public DbSet<BcmCmpImpcatedApplicationsVw> BcmCmpImpcatedApplicationsVw { get; private set; }
        public DbSet<BcmCmpDamagedAssetsDetail> BcmCmpDamagedAssetsDetails { get; private set; }
        public DbSet<BcmCmpDamagedAssetsDetailVw> BcmCmpDamagedAssetsDetailVw { get; private set; }

        public DbSet<BcmCmpCrisisEventManagementPlan> BcmCmpCrisisEventManagementPlans { get; private set; }
        public DbSet<BcmCmpCrisisEventManagementPlansVw> BcmCmpCrisisEventManagementPlansVw { get; private set; }

        public DbSet<BcmCmpTargetAudianceType> BcmCmpTargetAudianceTypes { get; private set; }

        public DbSet<BcmCmpWarningandCommunicatioPlan> BcmCmpWarningandCommunicatioPlans { get; private set; }

        public DbSet<BcmCmpWarningandCommunicatioPlanVw> BcmCmpWarningandCommunicatioPlanVw { get; private set; }

        public DbSet<BcmCmpOtherRequiredPlansActivatedPlan> BcmCmpOtherRequiredPlansActivatedPlans { get; private set; }

        public DbSet<BcmCmpOtherRequiredPlansActivatedPlanVw> BcmCmpOtherRequiredPlansActivatedPlanVw { get; private set; }

        public DbSet<BcmCmpCommunicationChannelsTargetAudianceTypeVw> BcmCmpCommunicationChannelsTargetAudianceTypeVw { get; private set; }

        public DbSet<ImpactMatricesVw> ImpactMatricesVw { get; private set; }

        public DbSet<BcmCmpRelatedCrisesResponsePlan> BcmCmpRelatedCrisesResponsePlans { get; private set; }

        public DbSet<BcmCmpRelatedCrisesResponsePlanVw> BcmCmpRelatedCrisesResponsePlanVw { get; private set; }


        #endregion


        #region ================= Exercises =============
        public DbSet<BcmEtExercise> BcmEtExercises { get; private set; }
        public DbSet<BcmEtExercisesVw> BcmEtExercisesVws { get; private set; }
        public DbSet<BcmEtTestsType> BcmEtTestsTypes { get; private set; }
        public DbSet<BcmEtParticipanetsVendor> BcmEtParticipanetsVendors { get; private set; }
        public DbSet<BcmEtParticipanetsVendorsVw> BcmEtParticipanetsVendorsVws { get; private set; }
        public DbSet<BcmEtExercisesSuccessCriterion> BcmEtExercisesSuccessCriterions { get; private set; }
        public DbSet<BcmEtExercisesSuccessCriteriaVw> BcmEtExercisesSuccessCriteriaVws { get; private set; }
        public DbSet<BcmEtRelatedBcp> BcmEtRelatedBcps { get; private set; }
        public DbSet<BcmEtRelatedBcpVw> BcmEtRelatedBcpVws { get; private set; }
        public DbSet<BcmEtExercisesReport> BcmEtExercisesReports { get; private set; }
        public DbSet<BcmEtExercisesReportVw> BcmEtExercisesReportVws { get; private set; }
        public DbSet<BcmEtExercisesRecord> BcmEtExercisesRecords { get; private set; }
        public DbSet<BcmEtExercisesRecordVw> BcmEtExercisesRecordVws { get; private set; }
        public DbSet<BcmEtCalenderYear> BcmEtCalenderYear { get; private set; }
        public DbSet<BcmEtExercisesTestCalender> BcmEtExercisesTestCalenders { get; private set; }
        public DbSet<BcmEtExercisesTestCalenderVw> BcmEtExercisesTestCalenderVw { get; private set; }
        public DbSet<BcmEtTimeExercisesTestCalender> BcmEtTimeExercisesTestCalenders { get; private set; }
        public DbSet<BcmPlanTestVw> BcmPlanTestVw { get; private set; }
        //Table Top Type Attribuites
        public DbSet<BcmEtTableTopTestMethod> BcmEtTableTopTestMethods { get; private set; }
        public DbSet<BcmEtTableTopTestMethodVw> BcmEtTableTopTestMethodVws { get; private set; }
        public DbSet<BcmEtTableTopPersonsInvolved> BcmEtTableTopPersonsInvolveds { get; private set; }
        public DbSet<BcmEtTableTopPersonsInvolvedVw> BcmEtTableTopPersonsInvolvedVw { get; private set; }
        public DbSet<BcmEtTableTopMethodDeficiency> BcmEtTableTopMethodDeficiencies { get; private set; }
        public DbSet<BcmEtTableTopMethodDeficiencieVw> BcmEtTableTopMethodDeficiencieVw { get; private set; }
        public DbSet<BcmEtTableTopMethodVerification> BcmEtTableTopMethodVerifications { get; private set; }
        public DbSet<BcmEtTableTopMethodVerificationVw> BcmEtTableTopMethodVerificationVws { get; private set; }
        public DbSet<BcmEtTableTopMethodReviewComment> BcmEtTableTopMethodReviewComments { get; private set; }
        public DbSet<BcmEtTableTopMethodReviewCommentVw> BcmEtTableTopMethodReviewCommentVw { get; private set; }
        public DbSet<BcmEtTableTopRecoveryPlan> BcmEtTableTopRecoveryPlans { get; private set; }
        public DbSet<BcmEtTableTopRecoveryPlanVw> BcmEtTableTopRecoveryPlanVw { get; private set; }

        public DbSet<BcmEtSimulationTestMethod> BcmEtSimulationTestMethods { get; private set; }
        public DbSet<BcmEtSimulationTestMethodVw> BcmEtSimulationTestMethodVw { get; private set; }
        public DbSet<BcmEtRolePlayOutTeam> BcmEtRolePlayOutTeams { get; private set; }
        public DbSet<BcmEtRolePlayOutTeamVw> BcmEtRolePlayOutTeamVw { get; private set; }
        public DbSet<BcmEtControlActionTeam> BcmEtControlActionTeams { get; private set; }
        public DbSet<BcmEtControlActionTeamVw> BcmEtControlActionTeamVw { get; private set; }
        public DbSet<BcmEtRecoveryTeam> BcmEtRecoveryTeams { get; private set; }
        public DbSet<BcmEtRecoveryTeamVw> BcmEtRecoveryTeamVw { get; private set; }
        public DbSet<BcmEtExternalDependency> BcmEtExternalDependencys { get; private set; }
        public DbSet<BcmEtExternalDependenciesVw> BcmEtExternalDependenciesVw { get; private set; }
        public DbSet<BcmEtSequenceActionSimulation> BcmEtSequenceActionSimulations { get; private set; }
        public DbSet<BcmEtAnalysisSimulation> BcmEtAnalysisSimulations { get; private set; }
        public DbSet<BcmEtLessonsLearned> BcmEtLessonsLearneds { get; private set; }

        public DbSet<BcmEtSimTestChangeRecommendation> BcmEtSimTestChangeRecommendations { get; private set; }

        public DbSet<BcmEtSimtestReviewComment> BcmEtSimtestReviewComments { get; private set; }
        public DbSet<BcmEtSimtestReviewCommentVw> BcmEtSimtestReviewCommentVw { get; private set; }

        //CHECK LIST EXERCISE
        public DbSet<BcmEtCheckListExerciseMethod> BcmEtCheckListExerciseMethods { get; private set; }
        public DbSet<BcmEtCheckListExerciseMethodVw> BcmEtCheckListExerciseMethodVw { get; private set; }
        public DbSet<BcmEtCheckListItem> BcmEtCheckListItems { get; private set; }

        public DbSet<BcmEtCheckListExerciseChangeRecommendation> BcmEtCheckListExerciseChangeRecommendations { get; private set; }
        public DbSet<BcmEtCheckListExerciseReviewComment> BcmEtCheckListExerciseReviewComments { get; private set; }
        public DbSet<BcmEtCheckListExerciseReviewCommentVw> BcmEtCheckListExerciseReviewCommentVw { get; private set; }

        // Call Tree EXERCISE

        public DbSet<BcmEtCallTreeExerciseMethod> BcmEtCallTreeExerciseMethods { get; private set; }
        public DbSet<BcmEtCallTreeExerciseMethodVw> BcmEtCallTreeExerciseMethodVw { get; private set; }
        public DbSet<BcmEtCallTreeExerciseListum> BcmEtCallTreeExerciseListAs { get; private set; }
        public DbSet<BcmEtCallTreeExerciseListAVw> BcmEtCallTreeExerciseListAVw { get; private set; }
        public DbSet<BcmEtCallTreeExerciseListB> BcmEtCallTreeExerciseListBs { get; private set; }
        public DbSet<BcmEtCallTreeExerciseListBVw> BcmEtCallTreeExerciseListBVw { get; private set; }
        public DbSet<BcmEtCallTreeReviewComment> BcmEtCallTreeReviewComments { get; private set; }
        public DbSet<BcmEtCallTreeReviewCommentVw> BcmEtCallTreeReviewCommentVw { get; private set; }


        #endregion




        #region ================  WCP ====================

        public DbSet<BcmWcpCommMapsFact> BcmWcpCommMapsFacts { get; private set; }
        public DbSet<BcmWcpCommMapsFactsVw> BcmWcpCommMapsFactsVws { get; private set; }
        public DbSet<BcmWcpCommMapsSubFact> BcmWcpCommMapsSubFacts { get; private set; }
        public DbSet<BcmWcpCommMapsSubFactsVw> BcmWcpCommMapsSubFactsVws { get; private set; }
        public DbSet<BcmWcpCommunicationMap> BcmWcpCommunicationMaps { get; private set; }
        public DbSet<BcmWcpCommunicationMapsVw> BcmWcpCommunicationMapsVws { get; private set; }
        public DbSet<BcmWcpCommunicationStructure> BcmWcpCommunicationStructures { get; private set; }
        public DbSet<BcmWcpCommunicationStructureVw> BcmWcpCommunicationStructureVws { get; private set; }
        public DbSet<BcmWcpExternalCommunication> BcmWcpExternalCommunications { get; private set; }
        public DbSet<BcmWcpExternalCommunicationVw> BcmWcpExternalCommunicationVws { get; private set; }
        public DbSet<BcmWcpRecordsDoc> BcmWcpRecordsDocs { get; private set; }
        public DbSet<BcmWcpRecordsDocsVw> BcmWcpRecordsDocsVws { get; private set; }
        public DbSet<BcmWcpCommunicationEntity> BcmWcpCommunicationEntities { get; private set; }
        public DbSet<BcmWcpCommunicationEntityVw> BcmWcpCommunicationEntityVws { get; private set; }
        public DbSet<BcmWcpInformationType> BcmWcpInformationTypes { get; private set; }
        public DbSet<BcmWcpRelatedPlansVw> BcmWcpRelatedPlansVws { get; private set; }
        public DbSet<BcmWcpRelatedPlan> BcmWcpRelatedPlans { get; private set; }
        public DbSet<BcmWcpRelatedDocuementsVw> BcmWcpRelatedDocuementsVws { get; private set; }
        public DbSet<BcmWcpRelatedDocuement> BcmWcpRelatedDocuements { get; private set; }
        public DbSet<BcmWcpMediaPressReleaseType> BcmWcpMediaPressReleaseTypes { get; private set; }
        public DbSet<BcmTargetAudianceType> BcmTargetAudianceTypes { get; private set; }
        public DbSet<BcmSocialMedia> BcmSocialMedias { get; private set; }
        public DbSet<BcmModeOfCommunication> BcmModeOfCommunications { get; private set; }
        public DbSet<BcmMediaAgency> BcmMediaAgencies { get; private set; }
        public DbSet<BcmWcpWcplan> BcmWcpWcplans { get; private set; }
        public DbSet<BcmWcpMediaCommunicationDuringCrisesVw> BcmWcpMediaCommunicationDuringCrisesVws { get; private set; }
        public DbSet<BcmWcpMediaCommunicationDuringCrises> BcmWcpMediaCommunicationDuringCrises { get; private set; }
        public DbSet<BcmWcpExternalStakeholdersCommDuringCrises> BcmWcpExternalStakeholdersCommDuringCrises { get; private set; }
        public DbSet<BcmWcpExternalStakeholdersCommDuringCrisesVw> BcmWcpExternalStakeholdersCommDuringCrisesVws { get; private set; }
        public DbSet<BcmWcpExternalStakeholdersCommAfterCrises> BcmWcpExternalStakeholdersCommAfterCrises { get; private set; }
        public DbSet<BcmWcpExternalStakeholdersCommAfterCrisesVw> BcmWcpExternalStakeholdersCommAfterCrisesVws { get; private set; }
        public DbSet<BcmWcpSocialMediaCommunicationDuringCrisesVw> BcmWcpSocialMediaCommunicationDuringCrisesVws { get; private set; }
        public DbSet<BcmWcpSocialMediaCommunicationDuringCrises> BcmWcpSocialMediaCommunicationDuringCrises { get; private set; }

        public DbSet<BcmWcpEmployeeCommunicationDuringCrises> BcmWcpEmployeeCommunicationDuringCrises { get; private set; }
        public DbSet<BcmWcpEmployeeCommunicationDuringCrisesVw> BcmWcpEmployeeCommunicationDuringCrisesVws { get; private set; }



        #endregion


        #region=====================CDI================

        public DbSet<BcmCdiMasterListDocument> BcmCdiMasterListDocuments { get; private set; }
        public DbSet<BcmCdiMasterListDocumentsVw> BcmCdiMasterListDocumentsVws { get; private set; }
        public DbSet<BcmCdiReviewingAuthorityVw> BcmCdiReviewingAuthorityVws { get; private set; }
        public DbSet<BcmCdiReviewingAuthority> BcmCdiReviewingAuthorities { get; private set; }
        public DbSet<BcmCdiApprovingAuthorityVw> BcmCdiApprovingAuthorityVws { get; private set; }
        public DbSet<BcmCdiApprovingAuthority> BcmCdiApprovingAuthorities { get; private set; }
        public DbSet<BcmCdiMasterListofRecordsItVw> BcmCdiMasterListofRecordsItVws { get; private set; }
        public DbSet<BcmCdiActionTakenbyQualityTeamVw> BcmCdiActionTakenbyQualityTeamVws { get; private set; }
        public DbSet<BcmCdiDocumentsType> BcmCdiDocumentsTypes { get; private set; }
        public DbSet<BcmCdiMasterListofRecordsIt> BcmCdiMasterListofRecordsIts { get; private set; }
        public DbSet<BcmCdiEffectedDocumentsWithChange> BcmCdiEffectedDocumentsWithChanges { get; private set; }
        public DbSet<BcmCdiActionTakenbyQualityTeam> BcmCdiActionTakenbyQualityTeams { get; private set; }
        public DbSet<BcmCdiEffectedDocumentsWithChangeVw> BcmCdiEffectedDocumentsWithChangeVws { get; private set; }
        public DbSet<BcmCdiDocumentChangeRequest> BcmCdiDocumentChangeRequests { get; private set; }
        public DbSet<BcmCdiDocumentChangeRequestVw> BcmCdiDocumentChangeRequestVws { get; private set; }


        #endregion



        #region ============ BCA ==============================================================================
        public DbSet<BcmBcaImprovementActionPlan> BcmBcaImprovementActionPlans { get; private set; }
        public DbSet<BcmBcaCorrectiveActionFormVw> BcmBcaCorrectiveActionFormVw { get; private set; }
        public DbSet<BcmBcaImprovementActionPlanVw> BcmBcaImprovementActionPlanVw { get; private set; }
        public DbSet<BcmBcaCorrectiveActionProgressReportVw> BcmBcaCorrectiveActionProgressReportVw { get; private set; }
        public DbSet<BcmBcaImprovementActionPlanDetailsVw> BcmBcaImprovementActionPlanDetailsVw { get; private set; }
        public DbSet<BcmBcaImprovementActionPlanPrepareVw> BcmBcaImprovementActionPlanPrepareVw { get; private set; }
        public DbSet<BcmBcaImprovementActionPlanReviewersVw> BcmBcaImprovementActionPlanReviewersVw { get; private set; }
        public DbSet<BcmBcaImprovementActionPlanDetail> BcmBcaImprovementActionPlanDetails { get; private set; }
        public DbSet<BcmBcaImprovementActionPlanReviewer> BcmBcaImprovementActionPlanReviewers { get; private set; }
        public DbSet<BcmBcaImprovementActionPlanPrepare> BcmBcaImprovementActionPlanPrepares { get; private set; }
        public DbSet<BcmBcaCorrectiveActionProgressReport> BcmBcaCorrectiveActionProgressReports { get; private set; }
        public DbSet<BcmBcaCorrectiveActionMeetingAttendance> BcmBcaCorrectiveActionMeetingAttendances { get; private set; }
        public DbSet<BcmBcaCorrectiveActionFormItem> BcmBcaCorrectiveActionFormItems { get; private set; }
        public DbSet<BcmBcaCorrectiveActionForm> BcmBcaCorrectiveActionForms { get; private set; }
        public DbSet<BcmBcaCorrectiveActionMeetingAttendanceVw> BcmBcaCorrectiveActionMeetingAttendanceVw { get; private set; }
        public DbSet<BcmBcaCorrectiveActionFormItemsVw> BcmBcaCorrectiveActionFormItemsVw { get; private set; }
        public DbSet<BcmBcaCorrectiveActionsReposrtDetial> BcmBcaCorrectiveActionsReposrtDetials { get; private set; }

        #endregion --------- End BCA --------------------------------------------------------------------------

        #region ============ ITDRP ==============================================================================
        public DbSet<BcmItdrpPlan> BcmItdrpPlans { get; private set; }
        public DbSet<BcmItdrpPlanVw> BcmItdrpPlanVw { get; private set; }
        public DbSet<BcmItdrpServicesandApp> BcmItdrpServicesandApps { get; private set; }
        public DbSet<BcmItdrpServicesAttribute> BcmItdrpServicesAttributes { get; private set; }
        public DbSet<BcmItdrpItlocation> BcmItdrpItlocations { get; private set; }
        public DbSet<BcmItdrpApprover> BcmItdrpApprovers { get; private set; }
        public DbSet<BcmItdrpReviewer> BcmItdrpReviewers { get; private set; }
        public DbSet<BcmItdrpVendor> BcmItdrpVendors { get; private set; }
        public DbSet<BcmItdrpTestPlanSchedule> BcmItdrpTestPlanSchedules { get; private set; }
        public DbSet<BcmItdrpRelatedPlan> BcmItdrpRelatedPlans { get; private set; }
        public DbSet<BcmItdrpRelatedDocument> BcmItdrpRelatedDocuments { get; private set; }
        public DbSet<BcmItdrpRecoveryTeamContact> BcmItdrpRecoveryTeamContacts { get; private set; }
        public DbSet<BcmItdrpRecoveryStep> BcmItdrpRecoverySteps { get; private set; }
        public DbSet<BcmItdrpPeriodicRecoverTestsType> BcmItdrpPeriodicRecoverTestsTypes { get; private set; }
        public DbSet<BcmItdrpPeriodicRecoverTest> BcmItdrpPeriodicRecoverTests { get; private set; }
        public DbSet<BcmItdrDocumentsVw> BcmItdrDocumentsVw { get; private set; }
        public DbSet<BcmItdrLocationsVw> BcmItdrLocationsVw { get; private set; }
        public DbSet<BcmItdrVendorsVw> BcmItdrVendorsVw { get; private set; }
        public DbSet<BcmItdrRecoveryTeamContactVw> BcmItdrRecoveryTeamContactVw { get; private set; }
        public DbSet<BcmItdrRelatedPlanVw> BcmItdrRelatedPlanVw { get; private set; }
        public DbSet<BcmItdrTestPlanScheduleVw> BcmItdrTestPlanScheduleVw { get; private set; }
        public DbSet<BcmItdrPeriodicRecoverTestsVw> BcmItdrPeriodicRecoverTestsVw { get; private set; }
        public DbSet<BcmExternalCommunicationChannel> BcmExternalCommunicationChannels { get; private set; }
        public DbSet<BcmItdrApproversVw> BcmItdrApproversVw { get; private set; }
        public DbSet<BcmItdrReviewersVw> BcmItdrReviewersVw { get; private set; }
        public DbSet<BcmItdrServicesandAppVw> BcmItdrServicesandAppVw { get; private set; }
        public DbSet<BcmItdrServicesAttributesVw> BcmItdrServicesAttributesVw { get; private set; }
        public DbSet<BcmItdrServicesandAttributesPlansVw> BcmItdrServicesandAttributesPlansVw { get; private set; }

        public DbSet<BcmItdrpPlanRelatedCriseEvent> BcmItdrpPlanRelatedCriseEvent { get; private set; }

        #endregion --------- End ITDRP --------------------------------------------------------------------------

        #region ======= MTX ========================
        public DbSet<BcmMtxMatrixServicesforBcrecovery> BcmMtxMatrixServicesforBcrecoverys { get; private set; }
        public DbSet<BcmMtxResourceMatrixItem> BcmMtxResourceMatrixItems { get; private set; }
        public DbSet<BcmMtxCommunicationMatrix> BcmMtxCommunicationMatrixs { get; private set; }
        public DbSet<BcmMtxMatrixServicesforBcrecoveryVw> BcmMtxMatrixServicesforBcrecoveryVw { get; private set; }
        public DbSet<BcmMtxCallTree> BcmMtxCallTrees { get; private set; }
        public DbSet<BcmMtxCompetenceMatrix> BcmMtxCompetenceMatrixs { get; private set; }
        public DbSet<BcmMtxOthersResourceMatrix> BcmMtxOthersResourceMatrixs { get; private set; }
        public DbSet<BcmMtxCommunicationMatrixVw> BcmMtxCommunicationMatrixVw { get; private set; }
        public DbSet<BcmMtxMasterDetail> BcmMtxMasterDetails { get; private set; }
        public DbSet<BcmMtxMasterDetailsVw> BcmMtxMasterDetailsVw { get; private set; }
        #endregion ======= MTX ========================

        #region ======= IAP ========================
        public DbSet<BcmIapAuditScheduleAuthor> BcmIapAuditScheduleAuthors { get; private set; }
        public DbSet<BcmIapAuditScheduleDate> BcmIapAuditScheduleDates { get; private set; }
        public DbSet<BcmIapAuditTrainingAttend> BcmIapAuditTrainingAttends { get; private set; }
        public DbSet<BcmIapAuditCheckList> BcmIapAuditCheckLists { get; private set; }
        public DbSet<BcmIapAuditDate> BcmIapAuditDates { get; private set; }
        public DbSet<BcmIapAuditPlan> BcmIapAuditPlans { get; private set; }
        public DbSet<BcmIapAuditschedule> BcmIapAuditschedules { get; private set; }
        public DbSet<BcmIapInternalauditor> BcmIapInternalauditors { get; private set; }
        public DbSet<BcmIapNcrauditor> BcmIapNcrauditors { get; private set; }
        public DbSet<BcmIapNonConfirmityRootCause> BcmIapNonConfirmityRootCauses { get; private set; }
        public DbSet<BcmIapNonConfirmityReport> BcmIapNonConfirmityReports { get; private set; }
        public DbSet<BcmIapNonConfirmityCorrectiveAction> BcmIapNonConfirmityCorrectiveActions { get; private set; }
        public DbSet<BcmIapAuditschedulevw> BcmIapAuditschedulevw { get; private set; }
        public DbSet<BcmIapAuditPlansDepartmentFunctionVw> BcmIapAuditPlansDepartmentFunctionVw { get; private set; }
        public DbSet<BcmIapNcrauditorsVw> BcmIapNcrauditorsVw { get; private set; }
        public DbSet<BcmIapAuditScheduleAuthorsVw> BcmIapAuditScheduleAuthorsVw { get; private set; }
        public DbSet<BcmIapAuditTrainingAttendVw> BcmIapAuditTrainingAttendVw { get; private set; }
        public DbSet<BcmIapInternalauditorsVw> BcmIapInternalauditorsVw { get; private set; }
        public DbSet<BcmIapNonConfirmityReportVw> BcmIapNonConfirmityReportVw { get; private set; }
        public DbSet<BcmIapNonConfirmityClosingNc> BcmIapNonConfirmityClosingNcs { get; private set; }
        public DbSet<BcmIapNcrauditorsClosing> BcmIapNcrauditorsClosings { get; private set; }
        public DbSet<BcmIapTrainingschedule> BcmIapTrainingschedules { get; private set; }
        public DbSet<BcmIapNonConfirmityCorrectiveActionsVw> BcmIapNonConfirmityCorrectiveActionsVw { get; private set; }
        public DbSet<BcmIapNonConfirmityClosingNcvw> BcmIapNonConfirmityClosingNcvw { get; private set; }
        public DbSet<BcmIapNcrauditorsClosingVw> BcmIapNcrauditorsClosingVw { get; private set; }
        public DbSet<BcmIapAuditPlanDepartment> BcmIapAuditPlanDepartments { get; private set; }
        public DbSet<BcmIapAuditPlanFunction> BcmIapAuditPlanFunctions { get; private set; }
        public DbSet<BcmIapAuditPlanFunctionVw> BcmIapAuditPlanFunctionVw { get; private set; }
        public DbSet<BcmIapAuditPlanDepartmentVw> BcmIapAuditPlanDepartmentVw { get; private set; }
        public DbSet<BcmIapFunctionDepartment> BcmIapFunctionDepartments { get; private set; }

        #endregion ======= IAP ========================

        #region ======================Risk====================================
        public DbSet<BcmRisk> BcmRisks { get; private set; }
        public DbSet<BcmRiskIndividualOwner> BcmRiskIndividualOwners { get; private set; }
        public DbSet<BcmRiskContextCategory> BcmRiskContextCategorys { get; private set; }
        public DbSet<BcmRiskImpactsCategory> BcmRiskImpactsCategorys { get; private set; }
        public DbSet<BcmRiskInterestedPartiesType> BcmRiskInterestedPartiesTypes { get; private set; }
        public DbSet<BcmRiskMitigationPlanStatus> BcmRiskMitigationPlanStatuss { get; private set; }
        public DbSet<BcmRiskEffectivness> BcmRiskEffectivness { get; private set; }
        public DbSet<BcmRiskControlType> BcmRiskControlTypes { get; private set; }
        public DbSet<BcmRiskTreatmentStatus> BcmRiskTreatmentStatus { get; private set; }
        public DbSet<BcmRiskControlMethod> BcmRiskControlMethods { get; private set; }
        public DbSet<BcmRiskDepartmentOwner> BcmRiskDepartmentOwners { get; private set; }
        public DbSet<BcmRiskAssessment> BcmRiskAssessments { get; private set; }
        public DbSet<BcmRiskRelatedDocument> BcmRiskRelatedDocuments { get; private set; }
        public DbSet<BcmRiskImpact> BcmRiskImpacts { get; private set; }
        public DbSet<BcmRiskInterestedParty> BcmRiskInterestedPartys { get; private set; }
        public DbSet<BcmRiskControl> BcmRiskControls { get; private set; }
        public DbSet<BcmRiskMitigation> BcmRiskMitigations { get; private set; }
        public DbSet<BcmRiskAcceptanceType> BcmRiskAcceptanceTypes { get; private set; }
        public DbSet<BcmRiskTreatment> BcmRiskTreatments { get; private set; }
        public DbSet<BcmRiskTreatmentSupportingDoc> BcmRiskTreatmentSupportingDocs { get; private set; }
        public DbSet<BcmRiskImpactScore> BcmRiskImpactScores { get; private set; }
        public DbSet<BcmRiskLikelyhood> BcmRiskLikelyhoods { get; private set; }
        public DbSet<BcmRiskTreatmentFollowUp> BcmRiskTreatmentFollowUps { get; private set; }
        public DbSet<BcmRiskRelatedProcess> BcmRiskRelatedProcess { get; private set; }
        public DbSet<BcmRiskRelatedPolicy> BcmRiskRelatedPolicys { get; private set; }
        public DbSet<BcmRiskDepartmentOwnerVw> BcmRiskDepartmentOwnerVw { get; private set; }
        public DbSet<BcmRiskRelatedDocumentsVw> BcmRiskRelatedDocumentsVw { get; private set; }
        public DbSet<BcmRiskRelatedPolicyVw> BcmRiskRelatedPolicyVw { get; private set; }
        public DbSet<BcmRiskRelatedProcessVw> BcmRiskRelatedProcessVw { get; private set; }
        public DbSet<BcmRiskIndividualOwnerVw> BcmRiskIndividualOwnerVw { get; private set; }
        public DbSet<BcmRiskTreatmentSupportingDocsVw> BcmRiskTreatmentSupportingDocsVw { get; private set; }
        public DbSet<BcmRiskTreatmentFollowUpVw> BcmRiskTreatmentFollowUpVw { get; private set; }
        public DbSet<BcmRiskRating> BcmRiskRatings { get; private set; }
        public DbSet<BcmRiskTreatmentVw> BcmRiskTreatmentVw { get; private set; }
        public DbSet<BcmRiskControlsVw> BcmRiskControlsVw { get; private set; }
        public DbSet<BcmRiskImpactVw> BcmRiskImpactVw { get; private set; }
        public DbSet<BcmRiskMitigationVw> BcmRiskMitigationVw { get; private set; }
        public DbSet<BcmRisksVw> BcmRisksVw { get; private set; }
        public DbSet<BcmRiskInterestedPartiesVw> BcmRiskInterestedPartiesVw { get; private set; }
        public DbSet<BcmRiskMatrix> BcmRiskMatrixs { get; private set; }
        public DbSet<BcmRiskMatrixVw> BcmRiskMatrixVw { get; private set; }
        #endregion

        #region ========================= CM =============================
        public DbSet<BcmCmRequest> BcmCmRequests { get; private set; }
        public DbSet<BcmCmRequestVw> BcmCmRequestVw { get; private set; }
        public DbSet<BcmCmApprovalVw> BcmCmApprovalVw { get; private set; }
        public DbSet<BcmCmApproval> BcmCmApprovals { get; private set; }
        public DbSet<BcmCmChangeRequestImpactAnalysis> BcmCmChangeRequestImpactAnalysis { get; private set; }
        public DbSet<BcmCmChangeRequestImpactAnalysisVw> BcmCmChangeRequestImpactAnalysisVw { get; private set; }

        public DbSet<BcmCmAffectedDocument> BcmCmAffectedDocuments { get; private set; }
        public DbSet<BcmCmAffectedDocumentVw> BcmCmAffectedDocumentVw { get; private set; }

        public DbSet<BcmCmApprovalSate> BcmCmApprovalSates { get; private set; }

        public DbSet<BcmCmRequiredActionPlan> BcmCmRequiredActionPlan { get; private set; }

        public DbSet<BcmCmActionPlanDetail> BcmCmActionPlanDetails { get; private set; }

        public DbSet<BcmCmChangeExecutionRecord> BcmCmChangeExecutionRecords { get; private set; }
        public DbSet<BcmCmChangeExecutionRecordVw> BcmCmChangeExecutionRecordVw { get; private set; }

        public DbSet<BcmCmStagesRequest> BcmCmStagesRequests { get; private set; }
        public DbSet<RequestDetailsVw> RequestDetailsVw { get; private set; }

        public DbSet<BcmCmRequestResourceRequirement> bcmCmRequestResourceRequirements { get; private set; }

        public DbSet<BcmCmSkillsRequired> BcmCmSkillsRequired { get; private set; }

        public DbSet<BcmCmActionPlanDetailsVw> BcmCmActionPlanDetailsVw { get; private set; }

        public DbSet<BcmCmSkillsRequiredVw> BcmCmSkillsRequiredVw { get; private set; }
        public DbSet<BcmCmRequestResourceRequirementVw> BcmCmRequestResourceRequirementVw { get; private set; }
        #endregion

        #region====================ATP+COP=================================================
        public DbSet<BcmAtpTypeoftraining> BcmAtpTypeoftrainings { get; private set; }
        public DbSet<BcmAtpTraining> BcmAtpTrainings { get; private set; }
        public DbSet<BcmAtpTrainingVw> BcmAtpTrainingVw { get; private set; }
        public DbSet<BcmCopOutsourcingproposal> BcmCopOutsourcingproposals { get; private set; }
        public DbSet<BcmCopServiceProviderAssessmentChecklist> BcmCopServiceProviderAssessmentChecklists { get; private set; }
        public DbSet<BcmCopServiceProviderBcpassessmentChecklist> BcmCopServiceProviderBcpassessmentChecklists { get; private set; }
        public DbSet<BcmCopExternalServiceProvider> BcmCopExternalServiceProviders { get; private set; }
        public DbSet<BcmCopOutsourcingproposalVw> BcmCopOutsourcingproposalVw { get; private set; }
        public DbSet<BcmCopServiceProviderAssessmentChecklistVw> BcmCopServiceProviderAssessmentChecklistVw { get; private set; }
        public DbSet<BcmCopExternalServiceProvidersVw> BcmCopExternalServiceProvidersVw { get; private set; }
        public DbSet<BcmCopProposalParticular> BcmCopProposalParticulars { get; private set; }
        public DbSet<BcmCopOthersParticular> BcmCopOthersParticulars { get; private set; }
        public DbSet<BcmCopProposalParticularsDoc> BcmCopProposalParticularsDocs { get; private set; }
        public DbSet<BcmCopProposalParticularsDocVw> BcmCopProposalParticularsDocVw { get; private set; }

        //public DbSet<RequestDetailsVw> RequestDetailsVw => throw new NotImplementedException();
        #endregion=====================================================================




        #endregion





        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
        {
            foreach (var entry in ChangeTracker.Entries<TraceEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedBy = session.UserId;
                        entry.Entity.CreatedOn = DateTime.UtcNow;
                        entry.Entity.ModifiedBy = 0;
                        entry.Entity.IsDeleted = false;
                        break;
                    case EntityState.Modified:
                        entry.Entity.ModifiedBy = session.UserId;
                        entry.Entity.ModifiedOn = DateTime.UtcNow;
                        break;
                    case EntityState.Deleted:
                        entry.Entity.ModifiedBy = session.UserId;
                        entry.Entity.ModifiedOn = DateTime.UtcNow;
                        entry.Entity.IsDeleted = true;
                        break;
                }

            }

            return await base.SaveChangesAsync(cancellationToken);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new SysUserVwConfig());
            modelBuilder.ApplyConfiguration(new SysNotificationConfig());
            #region =================== Main =================

            modelBuilder.ApplyConfiguration(new SysUserLogTimeConfig());
            modelBuilder.ApplyConfiguration(new SysUserLogTimeVwConfig());
            #endregion


            #region ==========  WH  ==========================

            modelBuilder.ApplyConfiguration(new WhUnitConfig());
            modelBuilder.ApplyConfiguration(new WhInventoryConfig());
            modelBuilder.ApplyConfiguration(new WhItemConfig());
            modelBuilder.ApplyConfiguration(new WhInventoriesDetaileConfig());
            modelBuilder.ApplyConfiguration(new WhTransactionsTypeConfig());
            modelBuilder.ApplyConfiguration(new WhItemTemplateConfig());

            #endregion



            #region =============== BCM ===========================

            #region =============== Main ===========================
            modelBuilder.ApplyConfiguration(new BcmSkillConfig());
            modelBuilder.ApplyConfiguration(new BcmPlansTypeConfig());
            modelBuilder.ApplyConfiguration(new BcmPositionConfig());
            modelBuilder.ApplyConfiguration(new BcmContactConfig());
            modelBuilder.ApplyConfiguration(new BcmVendorConfig());
            modelBuilder.ApplyConfiguration(new BcmVendorServicingConfig());
            modelBuilder.ApplyConfiguration(new BcmVendorVendorServicingConfig());
            modelBuilder.ApplyConfiguration(new BcmApplicationConfig());
            modelBuilder.ApplyConfiguration(new BcmApplicationDependencyConfig());
            modelBuilder.ApplyConfiguration(new BcmApplicationDependencyConfig());
            modelBuilder.ApplyConfiguration(new BcmApplicationContactConfig());
            modelBuilder.ApplyConfiguration(new BcmApplicationDepartmentConfig());
            modelBuilder.ApplyConfiguration(new BcmApplicationProActivityConfig());
            modelBuilder.ApplyConfiguration(new BcmApplicationDocumentConfig());
            modelBuilder.ApplyConfiguration(new BcmLocationConfig());
            modelBuilder.ApplyConfiguration(new BcmAssetConfig());
            modelBuilder.ApplyConfiguration(new BcmAssetLocationConfig());
            modelBuilder.ApplyConfiguration(new BcmAssetEmployeeConfig());
            modelBuilder.ApplyConfiguration(new BcmAssetFileConfig());
            modelBuilder.ApplyConfiguration(new BcmDocumentConfig());
            modelBuilder.ApplyConfiguration(new BcmDocumentAuthorConfig());
            modelBuilder.ApplyConfiguration(new BcmDocumentApproverConfig());
            modelBuilder.ApplyConfiguration(new BcmDocumentReviewerConfig());
            modelBuilder.ApplyConfiguration(new BcmNotificationConfig());


            modelBuilder.ApplyConfiguration(new BcmLookupCategoryConfig());
            modelBuilder.ApplyConfiguration(new BcmLookupDataConfig());
            modelBuilder.ApplyConfiguration(new BcmPlansConfig());
            modelBuilder.ApplyConfiguration(new BcmPlansVwConfig());
            modelBuilder.ApplyConfiguration(new SysScreenInstalledVwConfig());
            modelBuilder.ApplyConfiguration(new SysScreenInstalledConfig());
            modelBuilder.ApplyConfiguration(new SysScreenPermissionPropertiesVwConfig());
            #endregion

            #region =============== Framework ===========================

            modelBuilder.ApplyConfiguration(new BcmDepartmentConfig());
            modelBuilder.ApplyConfiguration(new BcmPolicyConfig());
            modelBuilder.ApplyConfiguration(new BcmPolicyRequirementConfig());
            modelBuilder.ApplyConfiguration(new BcmPolicyObjectiveConfig());
            modelBuilder.ApplyConfiguration(new BcmObjectiveMeasureConfig());
            modelBuilder.ApplyConfiguration(new BcmObjectiveMeasureDepartmentConfig());
            modelBuilder.ApplyConfiguration(new BcmCommitteeConfig());
            modelBuilder.ApplyConfiguration(new BcmCommitteeMeetingConfig());
            modelBuilder.ApplyConfiguration(new BcmCommitteeMeetingAgendaConfig());
            modelBuilder.ApplyConfiguration(new BcmCommitteeMeetingTopicConfig());
            modelBuilder.ApplyConfiguration(new BcmCommitteeMeetingResolutionConfig());
            modelBuilder.ApplyConfiguration(new BcmCommitteeMemberConfig());
            modelBuilder.ApplyConfiguration(new BcmCommitteeMeetingMemberConfig());
            modelBuilder.ApplyConfiguration(new BcmCommitteeMeetingMinuteConfig());
            modelBuilder.ApplyConfiguration(new BcmEmployeeConfig());
            modelBuilder.ApplyConfiguration(new BcmEmployeeSkillConfig());
            modelBuilder.ApplyConfiguration(new BcmEmployeePositionConfig());
            modelBuilder.ApplyConfiguration(new BcmReturnChecklistConfig());
            modelBuilder.ApplyConfiguration(new EntityConfigurations.BCM.Framework.BcmTeamConfig());
            modelBuilder.ApplyConfiguration(new BcmTeamPositionConfig());
            modelBuilder.ApplyConfiguration(new BcmRecoveryProcedureMatrixConfig());
            modelBuilder.ApplyConfiguration(new BcmRecoveryProcedureMatrixDetailConfig());
            modelBuilder.ApplyConfiguration(new BcmFunctionConfig());
            modelBuilder.ApplyConfiguration(new BcmFunctionDepartmentConfig());
            modelBuilder.ApplyConfiguration(new BcmITServiceAppConfig());
            modelBuilder.ApplyConfiguration(new BcmITServiceAppDepartmentConfig());
            #endregion

            #region =============== Activity ===========================
            modelBuilder.ApplyConfiguration(new BcmProActivityConfig());
            modelBuilder.ApplyConfiguration(new BcmProActivityOwnerConfig());
            modelBuilder.ApplyConfiguration(new BcmProActivityPersonsInvolveConfig());


            #endregion

            #region =============== BIA ===========================
            modelBuilder.ApplyConfiguration(new BcmBiaAssessmentConfig());
            modelBuilder.ApplyConfiguration(new BcmBiaPeriodImpactConfig());
            modelBuilder.ApplyConfiguration(new BcmBiaImpactPeriodConfig());
            modelBuilder.ApplyConfiguration(new BcmBiaImpactCriteriaConfig());
            modelBuilder.ApplyConfiguration(new BcmBiaImpactConfig());
            modelBuilder.ApplyConfiguration(new BcmBiaDependencyConfig());
            modelBuilder.ApplyConfiguration(new BcmBiaOtherDependencyConfig());
            modelBuilder.ApplyConfiguration(new BcmBiaDependencyOwnerConfig());
            modelBuilder.ApplyConfiguration(new BcmBiaBFCategoryConfig());
            modelBuilder.ApplyConfiguration(new BcmBiaBFOptionConfig());
            modelBuilder.ApplyConfiguration(new BcmBiaBFOptionDetailConfig());
            modelBuilder.ApplyConfiguration(new BcmBiaMMRConfig());
            modelBuilder.ApplyConfiguration(new BcmBiaRPOConfig());
            modelBuilder.ApplyConfiguration(new BcmBiaResourcesRequiredConfig());
            modelBuilder.ApplyConfiguration(new BcmBiaInterRelatedActivityConfig());
            modelBuilder.ApplyConfiguration(new BcmBiaProcessDependencyConfig());
            modelBuilder.ApplyConfiguration(new BcmBiaLocationDependencyConfig());
            modelBuilder.ApplyConfiguration(new BcmBiaCompletionHistoryConfig());
            modelBuilder.ApplyConfiguration(new BcmBiaApprovalConfig());
            modelBuilder.ApplyConfiguration(new BcmBiaReviewerConfig());
            modelBuilder.ApplyConfiguration(new BcmBiaAuthorConfig());
            modelBuilder.ApplyConfiguration(new BcmBiaReferenceConfig());

            #endregion

            #region =============== CR ===========================

            modelBuilder.ApplyConfiguration(new BcmCrThreatsScenarioConfig());
            modelBuilder.ApplyConfiguration(new BcmCrThreatsClassConfig());
            modelBuilder.ApplyConfiguration(new BcmCrThreatConfig());
            modelBuilder.ApplyConfiguration(new BcmCrThreatVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCrImpactsLookUpConfig());
            modelBuilder.ApplyConfiguration(new BcmCrLikelyHoodLookUpConfig());
            modelBuilder.ApplyConfiguration(new BcmCrThreatsRiskAssessmentConfig());
            modelBuilder.ApplyConfiguration(new BcmCrThreatsRiskAssessmentVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCrThreatsPlanConfig());
            modelBuilder.ApplyConfiguration(new BcmCrThreatsPlansVwConfig());
            modelBuilder.ApplyConfiguration(new BcmTeamTypeConfig());
            modelBuilder.ApplyConfiguration(new BcmCrCrisisResponsePlanConfig());
            modelBuilder.ApplyConfiguration(new BcmTeamMemberConfig());
            modelBuilder.ApplyConfiguration(new BcmTeamMemberVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCrCrisesResponseTeamVwsConfig());
            modelBuilder.ApplyConfiguration(new BcmTeamMembersRoleConfig());
            modelBuilder.ApplyConfiguration(new BcmTeamContactConfig());
            modelBuilder.ApplyConfiguration(new BcmTeamContactVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCrEmergencyContactConfig());
            modelBuilder.ApplyConfiguration(new BcmCrEmergencyContactVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCrPlanRecomendedFirstAidConfig());
            modelBuilder.ApplyConfiguration(new BcmCrPlanRecomendedFirstAidVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCrPlanMapConfig());
            modelBuilder.ApplyConfiguration(new BcmCrPlanMapsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCrPlanAdditionDocSourceConfig());
            modelBuilder.ApplyConfiguration(new BcmCrPlanAdditionDocSourcesVwConfig());
           





            #region =============== BCP ===========================
            modelBuilder.ApplyConfiguration(new BcmBcpPlanConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpPlanReviewerConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpPlanAuthorConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpPlanDocumentConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpPlanLocationConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpRoleConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpRecoveryActivityConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpRecoveryActivityPlanConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpCommunicationChannelTypeConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpResponsiblePartyTypeConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpScopeTypeConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpPlanCommunicationChannelConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpRecoveryActivityStepConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpRecoveryStepTeamConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpSupportingDocumentConfig());
            #endregion

            #endregion

            #region =============== Crises ===========================

            modelBuilder.ApplyConfiguration(new BcmCmpAssetTypeConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpCrisisEventManagementPlansVwConfig());



            modelBuilder.ApplyConfiguration(new BcmCmpCriseEventConfig());


            modelBuilder.ApplyConfiguration(new BcmCmpCasueConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpBcmCmpCasueVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpCriseEventVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpImpcatedApplicationConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpImpcatedApplicationsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpImpcatedLocationsByEventConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpImpcatedLocationsByEventVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpImpcatedProcessesByEventConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpImpcatedProcessesByEventVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpImpcatedEmpByEventConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpImpcatedEmpByEventVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpCrisisManagementPlanConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpCrisisManagementPlanVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpImpcatedVendorsByEventConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpImpcatedVendorsByEventVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpCrisesEventTeamConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpCrisesEventTeamVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpPlanTeamConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpPlanTeamVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpDamageAssetAssessmentConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpDamageAssetAssessmentVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpDamagedAssetsDetailConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpDamagedAssetsDetailVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpCommandCenterConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpCommandCenterVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpCommandCenterPlandConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpCommandCenterPlandVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpCommunicationChannelConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpCommunicationChannelsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpRelatedCoomuncationPlanConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpRelatedPlanVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpQualitativeAssessmentCheckListConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpQualitativeAssessmentCheckListItemConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpQualitativeAssessmentCheckListVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpExternalVendorCommuncationConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpExternalVendorCommuncationVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpCrisesImproveRecomendationConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpCrisesImproveRecomendationVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpSetupCommandCenterConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpSetupCommandCenterVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpTestsExerciseConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpTestsExercisesVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpCriseTypeConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpCrisisEventManagementPlanConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpTargetAudianceTypeConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpWarningandCommunicatioPlanConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpWarningandCommunicatioPlanVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpOtherRequiredPlansActivatedPlanConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpOtherRequiredPlansActivatedPlanVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpCommunicationChannelsTargetAudianceTypeConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpCommunicationChannelsTargetAudianceTypeVwConfig());
            modelBuilder.ApplyConfiguration(new ImpactMatricesVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpRelatedCrisesResponsePlanConfig());
            modelBuilder.ApplyConfiguration(new BcmCmpRelatedCrisesResponsePlanVwConfig());

            #endregion


            #region =========== FRP =========================

            modelBuilder.ApplyConfiguration(new BcmFrpInternalDependencyConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpInternalDependencyVwConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpRecoveryLocationConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpRecoveryLocationsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpRegulatoryReportConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpResourcesRequiredConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpResourcesRequiredVwConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpReuqiredDocumentConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpReuqiredDocumentsVwConfig());

            modelBuilder.ApplyConfiguration(new BcmFrpScenarioActivityConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpScenarioActivitiesVwConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpRecoveryScenarioConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpRecoveryScenariosVwConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpRecordsFileConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpRecordsFilesVwConfig());


            modelBuilder.ApplyConfiguration(new BcmFrpExternalDependencyConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpExternalDependencyVwConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpFunctionProcessConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpFunctionProcessVwConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpPreRequisiteChecklistConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpPreRequisiteChecklistVwConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpRecoveryTeamConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpRecoveryTeamsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpRelatedFunctionConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpRelatedFunctionsVwConfig());

            modelBuilder.ApplyConfiguration(new BcmFrpRecoverPlanConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpRecoverPlanVwConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpInternalContactListConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpExternalContactListConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpFunctionsContactConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpResourceConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpExternalContactListVwConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpInternalContactListVwConfig());
            modelBuilder.ApplyConfiguration(new BcmFrpFunctionsContactVwConfig());


            #endregion

            #region =============== BCP ===========================
            modelBuilder.ApplyConfiguration(new BcmBcpPlanConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpPlanReviewerConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpPlanAuthorConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpPlanDocumentConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpPlanLocationConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpRoleConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpRecoveryActivityConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpRecoveryActivityPlanConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpCommunicationChannelTypeConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpResponsiblePartyTypeConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpScopeTypeConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpPlanCommunicationChannelConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpRecoveryActivityStepConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpRecoveryStepTeamConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpSupportingDocumentConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpInitialResponseConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpResponsiblePartyConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpScopeConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpCommunicationplanConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpTargetAudinaceConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpInternalBcmcontactConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpVendorContactConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpBcpotherContactConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpRelatedExcersiseConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpRelatedPlanConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpReturnChecklistDetailConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpReturnChecklistConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpCommunicationChannelsModeConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpCommunicationChannelsModesVwConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpInternalBcmcontactVwConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpRecoveryActivityPlansVwConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpRecoveryActivityStepsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpRecoveryStepTeamsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpRelatedExcersiseVwConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpRelatedPlansVwConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpSupportingDocumentsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpTargetAudinaceVwConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpVendorContactVwConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpResponsiblePartiesVwConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpEmergencyContactConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpScopeAppConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpScopeProConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpScopeVendorConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpScopeServConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpScopeAppVwConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpScopeProVwConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpScopeServVwConfig());
            modelBuilder.ApplyConfiguration(new BcmBcpScopeVendorVwConfig());
            #endregion


            #region ==========  WCP  ==========================

            modelBuilder.ApplyConfiguration(new BcmWcpCommMapsFactConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpCommMapsFactsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpCommMapsSubFactConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpCommMapsSubFactsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpCommunicationEntityConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpCommunicationStructureConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpCommunicationMapConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpCommunicationMapsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpCommunicationStructureVwConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpExternalCommunicationConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpExternalCommunicationVwConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpRecordsDocConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpRecordsDocsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpRelatedPlanConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpWcplanConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpSocialMediaCommunicationDuringCrisesVwConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpSocialMediaCommunicationDuringCrisesConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpRelatedPlansVwConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpRelatedPlanConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpRelatedDocuementsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpRelatedDocuementConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpRecordsDocsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpRecordsDocConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpInformationTypeConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpMediaPressReleaseTypeConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpMediaCommunicationDuringCrisesVwConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpMediaCommunicationDuringCrisesConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpExternalStakeholdersCommDuringCrisesVwConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpExternalStakeholdersCommDuringCrisesConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpExternalStakeholdersCommAfterCrisesVwConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpExternalStakeholdersCommAfterCrisesConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpEmployeeCommunicationDuringCrisesVwConfig());
            modelBuilder.ApplyConfiguration(new BcmWcpEmployeeCommunicationDuringCrisesConfig());
            modelBuilder.ApplyConfiguration(new BcmTargetAudianceTypeConfig());
            modelBuilder.ApplyConfiguration(new BcmSocialMediaConfig());
            modelBuilder.ApplyConfiguration(new BcmModeOfCommunicationConfig());
            modelBuilder.ApplyConfiguration(new BcmMediaAgencyConfig());




            #endregion


            #region====================CDI======================

            modelBuilder.ApplyConfiguration(new BcmCdiMasterListofRecordsItConfig());
            modelBuilder.ApplyConfiguration(new BcmCdiMasterListDocumentConfig());
            modelBuilder.ApplyConfiguration(new BcmCdiEffectedDocumentsWithChangeConfig());
            modelBuilder.ApplyConfiguration(new BcmCdiDocumentsTypeConfig());
            modelBuilder.ApplyConfiguration(new BcmCdiDocumentChangeRequestConfig());
            modelBuilder.ApplyConfiguration(new BcmCdiApprovingAuthorityConfig());
            modelBuilder.ApplyConfiguration(new BcmCdiActionTakenbyQualityTeamVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCdiReviewingAuthorityConfig());
            modelBuilder.ApplyConfiguration(new BcmCdiMasterListDocumentsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCdiEffectedDocumentsWithChangeVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCdiDocumentChangeRequestVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCdiApprovingAuthorityVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCdiActionTakenbyQualityTeamConfig());
            modelBuilder.ApplyConfiguration(new BcmCdiReviewingAuthorityVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCdiMasterListofRecordsItVwConfig());


            #endregion

            #region ========= BCA ======================================================================
            modelBuilder.ApplyConfiguration(new BcmBcaImprovementActionPlanConfig());
            modelBuilder.ApplyConfiguration(new BcmBcaImprovementActionPlanDetailConfig());
            modelBuilder.ApplyConfiguration(new BcmBcaImprovementActionPlanReviewerConfig());
            modelBuilder.ApplyConfiguration(new BcmBcaImprovementActionPlanPrepareConfig());
            modelBuilder.ApplyConfiguration(new BcmBcaCorrectiveActionProgressReportConfig());
            modelBuilder.ApplyConfiguration(new BcmBcaImprovementActionPlanVwConfig());
            modelBuilder.ApplyConfiguration(new BcmBcaImprovementActionPlanReviewersVwConfig());
            modelBuilder.ApplyConfiguration(new BcmBcaImprovementActionPlanPrepareVwConfig());
            modelBuilder.ApplyConfiguration(new BcmBcaImprovementActionPlanDetailsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmBcaCorrectiveActionProgressReportVwConfig());
            modelBuilder.ApplyConfiguration(new BcmBcaCorrectiveActionMeetingAttendanceConfig());
            modelBuilder.ApplyConfiguration(new BcmBcaCorrectiveActionFormItemConfig());
            modelBuilder.ApplyConfiguration(new BcmBcaCorrectiveActionFormConfig());
            modelBuilder.ApplyConfiguration(new BcmBcaCorrectiveActionMeetingAttendanceVwConfig());
            modelBuilder.ApplyConfiguration(new BcmBcaCorrectiveActionFormItemsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmBcaCorrectiveActionsReposrtDetialConfig());
            modelBuilder.ApplyConfiguration(new BcmBcaCorrectiveActionFormVwConfig());


            #endregion

            #region ========= ITDRP ======================================================================
            modelBuilder.ApplyConfiguration(new BcmItdrpPlanConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrpPlanVwConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrpServicesandAppConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrpServicesAttributeConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrpItlocationConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrpApproverConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrpReviewerConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrpVendorConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrpTestPlanScheduleConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrpRelatedPlanConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrpRelatedDocumentConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrpRecoveryTeamContactConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrpRecoveryStepConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrpPeriodicRecoverTestsTypeConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrpPeriodicRecoverTestConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrDocumentsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrLocationsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrVendorsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrRecoveryTeamContactVwConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrRelatedPlanVwConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrTestPlanScheduleVwConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrPeriodicRecoverTestsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmExternalCommunicationChannelConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrApproversVwConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrReviewersVwConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrServicesAttributesVwConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrServicesandAppVwConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrServicesandAttributesPlansVwConfig());
            modelBuilder.ApplyConfiguration(new BcmItdrpPlanRelatedCriseEventConfig());
            #endregion ------- End ITDRP -------------------------------------------------------------------

            #region ==========  MTX  ==========================

            modelBuilder.ApplyConfiguration(new BcmMtxMatrixServicesforBcrecoveryConfig());
            modelBuilder.ApplyConfiguration(new BcmMtxResourceMatrixItemConfig());
            modelBuilder.ApplyConfiguration(new BcmMtxCommunicationMatrixConfig());
            modelBuilder.ApplyConfiguration(new BcmMtxMatrixServicesforBcrecoveryVwConfig());
            modelBuilder.ApplyConfiguration(new BcmMtxCallTreeConfig());
            modelBuilder.ApplyConfiguration(new BcmMtxCompetenceMatrixConfig());
            modelBuilder.ApplyConfiguration(new BcmMtxOthersResourceMatrixConfig());
            modelBuilder.ApplyConfiguration(new BcmMtxCommunicationMatrixVwConfig());
            modelBuilder.ApplyConfiguration(new BcmMtxMasterDetailConfig());
            modelBuilder.ApplyConfiguration(new BcmMtxMasterDetailsVwConfig());
            #endregion
            #region ==========  IAP  ==========================
            modelBuilder.ApplyConfiguration(new BcmIapAuditScheduleAuthorConfig());
            modelBuilder.ApplyConfiguration(new BcmIapAuditScheduleDateConfig());
            modelBuilder.ApplyConfiguration(new BcmIapAuditTrainingAttendConfig());
            modelBuilder.ApplyConfiguration(new BcmIapAuditCheckListConfig());
            modelBuilder.ApplyConfiguration(new BcmIapAuditDateConfig());
            modelBuilder.ApplyConfiguration(new BcmIapAuditPlanConfig());
            modelBuilder.ApplyConfiguration(new BcmIapAuditscheduleConfig());
            modelBuilder.ApplyConfiguration(new BcmIapInternalauditorConfig());
            modelBuilder.ApplyConfiguration(new BcmIapNcrauditorConfig());
            modelBuilder.ApplyConfiguration(new BcmIapNonConfirmityRootCauseConfig());
            modelBuilder.ApplyConfiguration(new BcmIapNonConfirmityReportConfig());
            modelBuilder.ApplyConfiguration(new BcmIapNonConfirmityCorrectiveActionConfig());
            modelBuilder.ApplyConfiguration(new BcmIapAuditschedulevwConfig());
            modelBuilder.ApplyConfiguration(new BcmIapAuditPlansDepartmentFunctionVwConfig());
            modelBuilder.ApplyConfiguration(new BcmIapNcrauditorsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmIapAuditScheduleAuthorsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmIapAuditTrainingAttendVwConfig());
            modelBuilder.ApplyConfiguration(new BcmIapInternalauditorsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmIapNonConfirmityReportVwConfig());
            modelBuilder.ApplyConfiguration(new BcmIapNonConfirmityClosingNcConfig());
            modelBuilder.ApplyConfiguration(new BcmIapNcrauditorsClosingConfig());
            modelBuilder.ApplyConfiguration(new BcmIapTrainingscheduleConfig());
            modelBuilder.ApplyConfiguration(new BcmIapNonConfirmityCorrectiveActionsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmIapNonConfirmityClosingNcvwConfig());
            modelBuilder.ApplyConfiguration(new BcmIapNcrauditorsClosingVwConfig());
            modelBuilder.ApplyConfiguration(new BcmIapAuditPlanDepartmentConfig());
            modelBuilder.ApplyConfiguration(new BcmIapAuditPlanFunctionConfig());
            modelBuilder.ApplyConfiguration(new BcmIapAuditPlanFunctionVwConfig());
            modelBuilder.ApplyConfiguration(new BcmIapAuditPlanDepartmentVwConfig());
            modelBuilder.ApplyConfiguration(new BcmIapFunctionDepartmentConfig());

            #endregion

            #region ===============Risk================================
            modelBuilder.ApplyConfiguration(new BcmRiskConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskIndividualOwnerConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskContextCategoryConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskInterestedPartiesTypeConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskImpactsCategoryConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskMitigationPlanStatusConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskEffectivnessConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskControlTypeConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskTreatmentStatusConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskControlMethodConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskDepartmentOwnerConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskAssessmentConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskRelatedDocumentConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskImpactConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskInterestedPartyConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskControlConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskMitigationConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskAcceptanceTypeConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskTreatmentConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskTreatmentSupportingDocConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskImpactScoreConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskLikelyhoodConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskTreatmentFollowUpConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskRelatedProcessConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskRelatedPolicyConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskDepartmentOwnerVwConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskRelatedDocumentsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskRelatedPolicyVwConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskRelatedProcessVwConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskIndividualOwnerVwConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskTreatmentSupportingDocsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskTreatmentFollowUpVwConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskRatingConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskTreatmentVwConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskControlsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskImpactVwConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskMitigationVwConfig());
            modelBuilder.ApplyConfiguration(new BcmRisksVwConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskInterestedPartiesVwConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskMatrixConfig());
            modelBuilder.ApplyConfiguration(new BcmRiskMatrixVwConfig());
            #endregion

            #region============ATP+COP================================================
            modelBuilder.ApplyConfiguration(new BcmAtpTypeoftrainingConfig());
            modelBuilder.ApplyConfiguration(new BcmAtpTrainingConfig());
            modelBuilder.ApplyConfiguration(new BcmAtpTrainingVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCopOutsourcingproposalConfig());
            modelBuilder.ApplyConfiguration(new BcmCopServiceProviderAssessmentChecklistConfig());
            modelBuilder.ApplyConfiguration(new BcmCopServiceProviderBcpassessmentChecklistConfig());
            modelBuilder.ApplyConfiguration(new BcmCopExternalServiceProviderConfig());
            modelBuilder.ApplyConfiguration(new BcmCopOutsourcingproposalVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCopServiceProviderAssessmentChecklistVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCopExternalServiceProvidersVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCopProposalParticularConfig());
            modelBuilder.ApplyConfiguration(new BcmCopOthersParticularConfig());
            modelBuilder.ApplyConfiguration(new BcmCopProposalParticularsDocConfig());
            modelBuilder.ApplyConfiguration(new BcmCopProposalParticularsDocVwConfig());

            #endregion==========================================================

            #region =========== Exercises ===============
            modelBuilder.ApplyConfiguration(new BcmEtExerciseConfig());
            modelBuilder.ApplyConfiguration(new BcmEtExercisesVwConfig());
            modelBuilder.ApplyConfiguration(new BcmEtTestsTypeConfig());
            modelBuilder.ApplyConfiguration(new BcmEtParticipanetsVendorConfig());
            modelBuilder.ApplyConfiguration(new BcmEtParticipanetsVendorsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmEtExercisesSuccessCriterionConfig());
            modelBuilder.ApplyConfiguration(new BcmEtExercisesSuccessCriteriaVwConfig());
            modelBuilder.ApplyConfiguration(new BcmEtRelatedBcpConfig());
            modelBuilder.ApplyConfiguration(new BcmEtRelatedBcpVwConfig());
            modelBuilder.ApplyConfiguration(new BcmEtExercisesReportConfig());
            modelBuilder.ApplyConfiguration(new BcmEtExercisesReportVwConfig());
            modelBuilder.ApplyConfiguration(new BcmEtExercisesRecordConfig());
            modelBuilder.ApplyConfiguration(new BcmEtExercisesRecordVwConfig());
            modelBuilder.ApplyConfiguration(new BcmEtExercisesTestCalenderConfig());
            modelBuilder.ApplyConfiguration(new BcmEtCalenderYearConfig());
            modelBuilder.ApplyConfiguration(new BcmEtExercisesTestCalenderVwConfig());

            modelBuilder.ApplyConfiguration(new BcmEtTimeExercisesTestCalenderConfig());
            modelBuilder.ApplyConfiguration(new BcmPlanTestVwConfig());
            //Table Top Type Attribuites
            modelBuilder.ApplyConfiguration(new BcmEtTableTopTestMethodConfig());
            modelBuilder.ApplyConfiguration(new BcmEtTableTopTestMethodVwConfig());
            modelBuilder.ApplyConfiguration(new BcmEtTableTopPersonsInvolvedConfig());
            modelBuilder.ApplyConfiguration(new BcmEtTableTopPersonsInvolvedVwConfig());
            modelBuilder.ApplyConfiguration(new BcmEtTableTopMethodDeficiencyConfig());
            modelBuilder.ApplyConfiguration(new BcmEtTableTopMethodDeficiencieVwConfig());
            modelBuilder.ApplyConfiguration(new BcmEtTableTopMethodVerificationConfig());
            modelBuilder.ApplyConfiguration(new BcmEtTableTopMethodVerificationVwConfig());
            modelBuilder.ApplyConfiguration(new BcmEtTableTopMethodReviewCommentConfig());
            modelBuilder.ApplyConfiguration(new BcmEtTableTopMethodReviewCommentVwConfig());
            modelBuilder.ApplyConfiguration(new BcmEtTableTopRecoveryPlanConfig());
            modelBuilder.ApplyConfiguration(new BcmEtTableTopRecoveryPlanVwConfig());

            modelBuilder.ApplyConfiguration(new BcmEtSimulationTestMethodConfig());
            modelBuilder.ApplyConfiguration(new BcmEtSimulationTestMethodVwConfig());
            modelBuilder.ApplyConfiguration(new BcmEtRolePlayOutTeamConfig());
            modelBuilder.ApplyConfiguration(new BcmEtRolePlayOutTeamVwConfig());
            modelBuilder.ApplyConfiguration(new BcmEtControlActionTeamConfig());
            modelBuilder.ApplyConfiguration(new BcmEtControlActionTeamVwConfig());
            modelBuilder.ApplyConfiguration(new BcmEtRecoveryTeamConfig());
            modelBuilder.ApplyConfiguration(new BcmEtRecoveryTeamVwConfig());
            modelBuilder.ApplyConfiguration(new BcmEtExternalDependencyConfig());
            modelBuilder.ApplyConfiguration(new BcmEtExternalDependenciesVwConfig());
            modelBuilder.ApplyConfiguration(new BcmEtSequenceActionSimulationConfig());
            modelBuilder.ApplyConfiguration(new BcmEtAnalysisSimulationConfig());
            modelBuilder.ApplyConfiguration(new BcmEtSimTestChangeRecommendationConfig());
            modelBuilder.ApplyConfiguration(new BcmEtSimtestReviewCommentConfig());
            modelBuilder.ApplyConfiguration(new BcmEtSimtestReviewCommentVwConfig());


            // CheckListExerciseMethod
            modelBuilder.ApplyConfiguration(new BcmEtCheckListExerciseMethodConfig());
            modelBuilder.ApplyConfiguration(new BcmEtCheckListExerciseMethodVwConfig());
            modelBuilder.ApplyConfiguration(new BcmEtCheckListItemConfig());
            modelBuilder.ApplyConfiguration(new BcmEtCheckListExerciseChangeRecommendationConfig());
            modelBuilder.ApplyConfiguration(new BcmEtCheckListExerciseReviewCommentConfig());
            modelBuilder.ApplyConfiguration(new BcmEtCheckListExerciseReviewCommentVwConfig());

            // Call Tree EXERCISE
            modelBuilder.ApplyConfiguration(new BcmEtCallTreeExerciseMethodConfig());
            modelBuilder.ApplyConfiguration(new BcmEtCallTreeExerciseMethodVwConfig());
            modelBuilder.ApplyConfiguration(new BcmEtCallTreeExerciseListumConfig());
            modelBuilder.ApplyConfiguration(new BcmEtCallTreeExerciseListAVwConfig());
            modelBuilder.ApplyConfiguration(new BcmEtCallTreeExerciseListBConfig());
            modelBuilder.ApplyConfiguration(new BcmEtCallTreeExerciseListBVwConfig());
            modelBuilder.ApplyConfiguration(new BcmEtCallTreeReviewCommentConfig());
            modelBuilder.ApplyConfiguration(new BcmEtCallTreeReviewCommentVwConfig());



            #endregion

            #region ================CM====================
            modelBuilder.ApplyConfiguration(new BcmCmRequestConfig());
            modelBuilder.ApplyConfiguration(new BcmCmRequestVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmChangeRequestImpactAnalysisConfig());
            modelBuilder.ApplyConfiguration(new BcmCmChangeRequestImpactAnalysisVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmAffectedDocumentConfig());
            modelBuilder.ApplyConfiguration(new BcmCmApprovalSateConfig());
            modelBuilder.ApplyConfiguration(new BcmCmRequiredActionPlanConfig());
            modelBuilder.ApplyConfiguration(new BcmCmActionPlanDetailConfig());
            modelBuilder.ApplyConfiguration(new BcmCmChangeExecutionRecordConfig());
            modelBuilder.ApplyConfiguration(new BcmCmStagesRequestConfig());
            modelBuilder.ApplyConfiguration(new BcmCmAffectedDocumentVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmChangeExecutionRecordVwConfig());
            modelBuilder.ApplyConfiguration(new RequestDetailsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmApprovalConfig());
            modelBuilder.ApplyConfiguration(new BcmCmApprovalVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmRequestResourceRequirementConfig());
            modelBuilder.ApplyConfiguration(new BcmCmSkillsRequiredConfig());
            modelBuilder.ApplyConfiguration(new BcmCmActionPlanDetailsVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmSkillsRequiredVwConfig());
            modelBuilder.ApplyConfiguration(new BcmCmRequestResourceRequirementVwConfig());





            #endregion

            #region =============== Seeding ===========================
            Seeding_BCM_LookupCategory.Seeding(modelBuilder);
            Seeding_BCM_Framework_LookupCategory.Seeding(modelBuilder);
            Seeding_BCM_Pro_BIA_LookupCategory.Seeding(modelBuilder);
            Seeding_BCM_BCP_LookupCategory.Seeding(modelBuilder);
            Seeding_BCM_CMP_LookupCategory.Seeding(modelBuilder);
            Seeding_BCM_ET_LookupCategory.Seeding(modelBuilder);
            Seeding_BCM_IAP_LookupCategory.Seeding(modelBuilder);
            Seeding_BCM_ITDRP_LookupCategory.Seeding(modelBuilder);
            #endregion
            #endregion



        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Name=DefaultConnection");
            }
        }
        //   partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}


