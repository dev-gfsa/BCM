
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

using Logix.Domain.WF;
using Logix.Domain.WH;
using Microsoft.EntityFrameworkCore;


namespace Logix.Application.Common
{
    public interface IApplicationDbContext
    {


        #region ============== Main ======================
        DbSet<SysSystem> SysSystems { get; }
        DbSet<SysScreen> SysScreens { get; }
        DbSet<SysAnnouncement> SysAnnouncements { get; }
        DbSet<SysAnnouncementVw> SysAnnouncementVws { get; }
        DbSet<SysAnnouncementLocationVw> SysAnnouncementLocationVws { get; }
        DbSet<SysLookupCategory> SysLookupCategories { get; }
        DbSet<SysLookupData> SysLookupData { get; }
        DbSet<SysLookupDataVw> SysLookupDataVws { get; }
        DbSet<SysDepartment> SysDepartments { get; }
        DbSet<SysDepartmentVw> SysDepartmentVws { get; }
        DbSet<SysDepartmentCatagory> SysDepartmentCatagories { get; }
        DbSet<SysGroup> SysGroups { get; }
        DbSet<SysGroupVw> SysGroupVw { get; }
        DbSet<SysScreenPermission> SysScreenPermissions { get; }
        DbSet<SysScreenPermissionVw> SysScreenPermissionVws { get; }
        DbSet<SysBranchVw> SysBranchVws { get; }
        DbSet<SysNotification> SysNotifications { get; }
        DbSet<SysProperty> SysProperties { get; }
        DbSet<SysPropertiesVw> SysPropertiesVws { get; }
        DbSet<SysPropertyValue> SysPropertyValues { get; }
        DbSet<SysPropertyValuesVw> SysPropertyValuesVws { get; }
        DbSet<SysScreenProperty> SysScreenProperties { get; }
        DbSet<SysScreenPermissionProperty> SysScreenPermissionProperties { get; }
        DbSet<SysScreenPermissionPropertiesVw> SysScreenPermissionPropertiesVws { get; }
        DbSet<SysCustomerType> SysCustomerTypes { get; }
        DbSet<SysCustomerGroup> SysCustomerGroups { get; }
        DbSet<SysCustomerGroupAccount> SysCustomerGroupAccounts { get; }
        DbSet<SysCustomerGroupAccountsVw> SysCustomerGroupAccountsVws { get; }
        DbSet<SysLicense> SysLicenses { get; }
        DbSet<SysLicensesVw> SysLicensesVws { get; }
        DbSet<SysFavMenu> SysFavMenus { get; }
        DbSet<SysFile> SysFiles { get; }

        DbSet<InvestBranch> InvestBranches { get; }
        DbSet<InvestBranchVw> InvestBranceshVws { get; }

        DbSet<SysCurrency> SysCurrency { get; }
        DbSet<SysCurrencyListVw> SysCurrencyListVws { get; }

        DbSet<SysExchangeRate> SysExchangeRates { get; }
        DbSet<SysExchangeRateVw> SysExchangeRatesVws { get; }
        DbSet<SysExchangeRateListVW> SysExchangeRateListsVws { get; }

        DbSet<SysUser> SysUsers { get; }
        DbSet<SysUserVw> SysUserVws { get; }
        DbSet<SysScreenInstalled> SysScreenInstalleds { get; }
        DbSet<SysScreenInstalledVw> SysScreenInstalledVws { get; }
        DbSet<SysTasksVw> SysTasksVws { get; }
        DbSet<SysCites> SysCites { get; }

        DbSet<SysCustomerBranch> SysCustomerBranches { get; }
        DbSet<SysCustomerBranchVw> SysCustomerBranchVws { get; }
        DbSet<SysCustomerCoType> SysCustomerCoTypes { get; }

        DbSet<SysPoliciesProcedure> SysPoliciesProcedures { get; }
        DbSet<SysPoliciesProceduresVw> SysPoliciesProceduresVws { get; }

        DbSet<SysVatGroup> SysVatGroups { get; }
        DbSet<SysCustomerVw> SysCustomerVws { get; }
        DbSet<SysCustomerContact> SysCustomerContacts { get; }
        DbSet<SysCustomerContactVw> SysCustomerContactVws { get; }
        DbSet<SysCustomerFile> SysCustomerFiles { get; }
        DbSet<SysCustomerFilesVw> SysCustomerFilesVws { get; }

        DbSet<SysTemplate> SysTemplates { get; }
        DbSet<SysTemplateVw> SysTemplateVws { get; }

        DbSet<SysForm> SysForms { get; }
        DbSet<SysFormsVw> SysFormsVws { get; }

        DbSet<SysSettingExport> SysSettingExports { get; }
        DbSet<SysSettingExportVw> SysSettingExportVws { get; }
        DbSet<SysActivityLog> SysActivityLogs { get; }
        DbSet<SysActivityLogVw> SysActivityLogVws { get; }
        DbSet<SysUserLogTime> SysUserLogTimes { get; }
        DbSet<SysUserLogTimeVw> SysUserLogTimeVws { get; }
        DbSet<SysUserTracking> SysUserTrackings { get; }
        DbSet<SysUserTrackingVw> SysUserTrackingVws { get; }




        DbSet<Domain.Main.InvestEmployee> InvestEmployees { get; }
        DbSet<InvestEmployeeVvw> InvestEmployeeVvws { get; }

        DbSet<SysUserType> SysUserTypes { get; }
        DbSet<SysVersion> SysVersions { get; }

        DbSet<SysDynamicAttribute> SysDynamicAttributes { get; }
        DbSet<SysDynamicAttributesVw> SysDynamicAttributesVws { get; }
        DbSet<SysDynamicAttributeDataType> SysDynamicAttributeDataTypes { get; }
        DbSet<SysScreenVw> SysScreenVws { get; }
        DbSet<SysVatGroupVw> SysVatGroupVws { get; }
        DbSet<SysMailServer> SysMailServer { get; }
        DbSet<SysCountry> SysCountrys { get; }
        DbSet<SysCountryVw> SysCountryVws { get; }
        DbSet<CrmEmailTemplateAttach> CrmEmailTemplateAttachs { get; }


        #endregion





        #region ============ RPT ==================
        DbSet<RptReport> RptReports { get; }
        DbSet<RptCustomReport> RptCustomReports { get; }
        #endregion --------- End RPT ----------------
        //=======================Gb=========

     


        #region =========WF==================================
        DbSet<WfAppGroup> WfAppGroups { get; }
        DbSet<WfAppGroupsVw> WfAppGroupsVws { get; }

        DbSet<WfAppType> WfAppTypes { get; }
        DbSet<WfAppTypeVw> WfAppTypeVws { get; }

        DbSet<WfAppTypeTable> WfAppTypeTables { get; }
        DbSet<WfLookUpCatagory> WfLookUpCatagories { get; }
        DbSet<WfStepsTransactionsVw> WfStepsTransactionsVws { get; }
        DbSet<WfStepsTransaction> WfStepsTransactions { get; }
        DbSet<WfStepsVw> WfStepsVws { get; }
        DbSet<WfStep> WfSteps { get; }
        DbSet<WfApplicationsStatus> WfApplicationsStatuss { get; }
        DbSet<WfApplicationsStatusVw> WfApplicationsStatusVws { get; }
        DbSet<WfApplication> WfApplications { get; }
        DbSet<WfApplicationsVw> WfApplicationsVws { get; }
        DbSet<WfDynamicValue> WfDynamicValues { get; }
        DbSet<WfStatus> WfStatuss { get; }
        DbSet<WfStepsNotification> WfStepsNotifications { get; }
        #endregion

        #region ======= WH ========================

        DbSet<WhUnit> WhUnits { get; }
        DbSet<WhInventory> WhInventorys { get; }
        DbSet<WhItem> WhItems { get; }
        DbSet<WhInventoriesDetaile> WhInventoriesDetailes { get; }
        DbSet<WhTransactionsType> WhTransactionsTypes { get; }
        DbSet<WhItemTemplate> WhItemTemplates { get; }

        #endregion ======= WH ======================== 




        #region =============== CRM ===========================

        #endregion

        #region =============== BCM ===========================
        #region =============== Main ===========================
        DbSet<BcmSkill> BcmSkills { get; }
        DbSet<BcmPosition> BcmPositions { get; }
        DbSet<BcmContact> BcmContacts { get; }
        DbSet<BcmVendor> BcmVendors { get; }
        DbSet<BcmVendorServicing> BcmVendorServicings { get; }
        DbSet<BcmVendorVendorServicing> BcmVendorVendorServicings { get; }
        DbSet<BcmApplication> BcmApplications { get; }
        DbSet<BcmApplicationDependency> BcmApplicationDependencies { get; }
        DbSet<BcmApplicationContact> BcmApplicationContacts { get; }
        DbSet<BcmApplicationDepartment> BcmApplicationDepartments { get; }
        DbSet<BcmApplicationProActivity> BcmApplicationProActivities { get; }
        DbSet<BcmApplicationDocument> BcmApplicationDocuments { get; }
        DbSet<BcmLocation> BcmLocations { get; }
        DbSet<BcmAsset> BcmAssets { get; }
        DbSet<BcmAssetLocation> BcmAssetLocations { get; }
        DbSet<BcmAssetEmployee> BcmAssetEmployees { get; }
        DbSet<BcmAssetFile> BcmAssetFiles { get; }
        DbSet<BcmDocument> BcmDocuments { get; }
        DbSet<BcmDocumentAuthor> BcmDocumentAuthors { get; }
        DbSet<BcmDocumentApprover> BcmDocumentApprovers { get; }
        DbSet<BcmDocumentReviewer> BcmDocumentReviewers { get; }


        DbSet<BcmLookupCategory> BcmLookupCategories { get; }
        DbSet<BcmLookupData> BcmLookupData { get; }
        DbSet<BcmPlans> BcmPlans { get; }
        DbSet<BcmPlansType> BcmPlansTypes { get; }
        DbSet<BcmPlansVw> BcmPlansVw { get; }
        DbSet<BcmNotification> BcmNotifications { get; }
        #endregion
        #region =============== Framework ===========================
        DbSet<BcmDepartment> BcmDepartments { get; }
        DbSet<BcmPolicy> BcmPolicies { get; }
        DbSet<BcmPolicyRequirement> BcmPolicyRequirements { get; }
        DbSet<BcmPolicyObjective> BcmPolicyObjectives { get; }
        DbSet<BcmObjectiveMeasure> BcmObjectiveMeasures { get; }
        DbSet<BcmObjectiveMeasureDepartment> BcmObjectiveMeasureDepartments { get; }
        DbSet<BcmCommittee> BcmCommittees { get; }
        DbSet<BcmCommitteeMeeting> BcmCommitteeMeetings { get; }
        DbSet<BcmCommitteeMeetingAgenda> BcmCommitteeMeetingAgendas { get; }
        DbSet<BcmCommitteeMeetingTopic> BcmCommitteeMeetingTopics { get; }
        DbSet<BcmCommitteeMeetingResolution> BcmCommitteeMeetingResolutions { get; }
        DbSet<BcmCommitteeMember> BcmCommitteeMembers { get; }
        DbSet<BcmCommitteeMeetingMember> BcmCommitteeMeetingMembers { get; }
        DbSet<BcmCommitteeMeetingMinute> BcmCommitteeMeetingMinutes { get; }
        DbSet<BcmEmployee> BcmEmployees { get; }
        DbSet<BcmEmployeeSkill> BcmEmployeeSkills { get; }
        DbSet<BcmEmployeePosition> BcmEmployeePositions { get; }
        DbSet<BcmReturnChecklist> BcmReturnChecklists { get; }
        DbSet<BcmTeam> BcmTeams { get; }
        DbSet<BcmTeamPosition> BcmTeamPositions { get; }
        DbSet<BcmRecoveryProcedureMatrix> BcmRecoveryProcedureMatrixs { get; }
        DbSet<BcmRecoveryProcedureMatrixDetail> BcmRecoveryProcedureMatrixDetails { get; }
        DbSet<BcmFunction> BcmFunctions { get; }
        DbSet<BcmFunctionDepartment> BcmFunctionDepartments { get; }
        DbSet<BcmITServiceApp> BcmITServiceApps { get; }
        DbSet<BcmITServiceAppDepartment> BcmITServiceAppDepartments { get; }

        #endregion
        #region =============== Activity ===========================

        DbSet<BcmProActivity> BcmProActivities { get; }
        DbSet<BcmProActivityOwner> BcmProActivityOwners { get; }
        DbSet<BcmProActivityPersonsInvolve> BcmProActivityPersonsInvolves { get; }
        #endregion
        #region =============== BIA ===========================
        DbSet<BcmBiaAssessment> BcmBiaAssessments { get; }
        DbSet<BcmBiaPeriodImpact> BcmBiaPeriodImpacts { get; }
        DbSet<BcmBiaImpactPeriod> BcmBiaImpactPeriods { get; }
        DbSet<BcmBiaImpactCriteria> BcmBiaImpactCriterias { get; }
        DbSet<BcmBiaImpact> BcmBiaImpacts { get; }
        DbSet<BcmBiaDependency> BcmBiaDependencies { get; }
        DbSet<BcmBiaOtherDependency> BcmBiaOtherDependencies { get; }
        DbSet<BcmBiaDependencyOwner> BcmBiaDependencyOwners { get; }
        DbSet<BcmBiaBFCategory> BcmBiaBFCategories { get; }
        DbSet<BcmBiaBFOption> BcmBiaBFOptions { get; }
        DbSet<BcmBiaBFOptionDetail> BcmBiaBFOptionDetails { get; }
        DbSet<BcmBiaMMR> BcmBiaMMRs { get; }
        DbSet<BcmBiaRPO> BcmBiaRPOs { get; }
        DbSet<BcmBiaResourcesRequired> BcmBiaResourcesRequireds { get; }
        DbSet<BcmBiaInterRelatedActivity> BcmBiaInterRelatedActivities { get; }
        DbSet<BcmBiaProcessDependency> BcmBiaProcessDependencies { get; }
        DbSet<BcmBiaLocationDependency> BcmBiaLocationDependencies { get; }
        DbSet<BcmBiaCompletionHistory> BcmBiaCompletionHistories { get; }
        DbSet<BcmBiaApproval> BcmBiaApprovals { get; }
        DbSet<BcmBiaReviewer> BcmBiaReviewers { get; }
        DbSet<BcmBiaAuthor> BcmBiaAuthors { get; }
        DbSet<BcmBiaReference> BcmBiaReferences { get; }

        #endregion
        #region =============== Crises ===========================

        DbSet<BcmCmpCommunicationChannelsTargetAudianceType> BcmCmpCommunicationChannelsTargetAudianceTypes { get; }
        DbSet<BcmCmpCommunicationChannelsTargetAudianceTypeVw> BcmCmpCommunicationChannelsTargetAudianceTypeVw { get; }
        DbSet<BcmCmpCriseType> BcmCmpCriseTypes { get; }
        DbSet<BcmCmpCasue> BcmCmpCasues { get; }
        DbSet<BcmCmpCriseEvent> BcmCmpCriseEvents { get; }
        DbSet<BcmCmpBcmCmpCasueVw> BcmCmpBcmCmpCasueVw { get; }
        DbSet<BcmCmpCriseEventVw> BcmCmpCriseEventVws { get; }
        DbSet<BcmCmpImpcatedLocationsByEvent> BcmCmpImpcatedLocationsByEvents { get; }
        DbSet<BcmCmpImpcatedLocationsByEventVw> BcmCmpImpcatedLocationsByEventVws { get; }

        DbSet<BcmCmpImpcatedProcessesByEvent> BcmCmpImpcatedProcessesByEvents { get; }
        DbSet<BcmCmpImpcatedEmpByEventVw> BcmCmpImpcatedEmpByEventVws { get; }
        DbSet<BcmCmpImpcatedEmpByEvent> BcmCmpImpcatedEmpByEvents { get; }
        DbSet<BcmCmpCrisisManagementPlan> BcmCmpCrisisManagementPlans { get; }
        DbSet<BcmCmpImpcatedApplication> BcmCmpImpcatedApplications { get; }
        DbSet<BcmCmpImpcatedApplicationsVw> BcmCmpImpcatedApplicationsVw { get; }

        DbSet<BcmCmpCrisisManagementPlanVw> BcmCmpCrisisManagementPlanVws { get; }
        DbSet<BcmCmpImpcatedVendorsByEvent> BcmCmpImpcatedVendorsByEvents { get; }
        DbSet<BcmCmpImpcatedVendorsByEventVw> BcmCmpImpcatedVendorsByEventVws { get; }
        DbSet<BcmCmpCrisesEventTeam> BcmCmpCrisesEventTeams { get; }
        DbSet<BcmCmpCrisesEventTeamVw> BcmCmpCrisesEventTeamVws { get; }
        DbSet<BcmCmpPlanTeam> BcmCmpPlanTeams { get; }
        DbSet<BcmCmpPlanTeamVw> BcmCmpPlanTeamVws { get; }
        DbSet<BcmCmpDamageAssetAssessment> BcmCmpDamageAssetAssessments { get; }
        DbSet<BcmCmpDamageAssetAssessmentVw> BcmCmpDamageAssetAssessmentVws { get; }
        DbSet<BcmCmpDamagedAssetsDetail> BcmCmpDamagedAssetsDetails { get; }
        DbSet<BcmCmpCommandCenter> BcmCmpCommandCenters { get; }
        DbSet<BcmCmpCommandCenterVw> BcmCmpCommandCenterVws { get; }
        DbSet<BcmCmpCommandCenterPland> BcmCmpCommandCenterPlands { get; }
        DbSet<BcmCmpCommandCenterPlandVw> BcmCmpCommandCenterPlandVws { get; }
        DbSet<BcmCmpCommunicationChannel> BcmCmpCommunicationChannels { get; }
        DbSet<BcmCmpCommunicationChannelsVw> BcmCmpCommunicationChannelsVws { get; }
        DbSet<BcmCmpRelatedComuncationPlan> BcmCmpRelatedComuncationPlans { get; }
        DbSet<BcmCmpRelatedPlanVw> BcmCmpRelatedPlanVws { get; }
        DbSet<BcmCmpQualitativeAssessmentCheckList> BcmCmpQualitativeAssessmentCheckLists { get; }
        DbSet<BcmCmpQualitativeAssessmentCheckListVw> BcmCmpQualitativeAssessmentCheckListVws { get; }

        DbSet<BcmCmpQualitativeAssessmentCheckListItem> BcmCmpQualitativeAssessmentCheckListItem { get; }
        DbSet<BcmCmpExternalVendorCommuncation> BcmCmpExternalVendorCommuncations { get; }
        DbSet<BcmCmpExternalVendorCommuncationVw> BcmCmpExternalVendorCommuncationVws { get; }
        DbSet<BcmCmpCrisesImproveRecomendation> BcmCmpCrisesImproveRecomendations { get; }
        DbSet<BcmCmpCrisesImproveRecomendationVw> BcmCmpCrisesImproveRecomendationVws { get; }
        DbSet<BcmCmpSetupCommandCenter> BcmCmpSetupCommandCenters { get; }
        DbSet<BcmCmpSetupCommandCenterVw> BcmCmpSetupCommandCenterVws { get; }
        DbSet<BcmCmpTestsExercise> BcmCmpTestsExercises { get; }
        DbSet<BcmCmpTestsExercisesVw> BcmCmpTestsExercisesVws { get; }
        DbSet<BcmCmpDamagedAssetsDetailVw> BcmCmpDamagedAssetsDetailVw { get; }
        DbSet<BcmCmpCrisisEventManagementPlan> BcmCmpCrisisEventManagementPlans { get; }
        DbSet<BcmCmpCrisisEventManagementPlansVw> BcmCmpCrisisEventManagementPlansVw { get; }
        DbSet<BcmCmpTargetAudianceType> BcmCmpTargetAudianceTypes { get; }
        DbSet<BcmCmpWarningandCommunicatioPlan> BcmCmpWarningandCommunicatioPlans { get; }
        DbSet<BcmCmpOtherRequiredPlansActivatedPlan> BcmCmpOtherRequiredPlansActivatedPlans { get; }
        DbSet<BcmCmpOtherRequiredPlansActivatedPlanVw> BcmCmpOtherRequiredPlansActivatedPlanVw { get; }

        DbSet<BcmCmpWarningandCommunicatioPlanVw> BcmCmpWarningandCommunicatioPlanVw { get; }

        DbSet<ImpactMatricesVw> ImpactMatricesVw { get; }

        DbSet<BcmCmpRelatedCrisesResponsePlan> BcmCmpRelatedCrisesResponsePlans { get; }

        DbSet<BcmCmpRelatedCrisesResponsePlanVw> BcmCmpRelatedCrisesResponsePlanVw { get; } 


        #endregion
        #region =============== BCP ===========================
        DbSet<BcmBcpPlan> BcmBcpPlans { get; }
        DbSet<BcmBcpPlanReviewer> BcmBcpPlanReviewers { get; }
        DbSet<BcmBcpPlanAuthor> BcmBcpPlanAuthors { get; }
        DbSet<BcmBcpPlanDocument> BcmBcpPlanDocuments { get; }
        DbSet<BcmBcpPlanLocation> BcmBcpPlanLocations { get; }
        DbSet<BcmBcpRole> BcmBcpRoles { get; }
        DbSet<BcmBcpRecoveryActivity> BcmBcpRecoveryActivities { get; }
        DbSet<BcmBcpRecoveryActivityPlan> BcmBcpRecoveryActivityPlans { get; }
        DbSet<BcmBcpCommunicationChannelType> BcmBcpCommunicationChannelTypes { get; }
        DbSet<BcmBcpResponsiblePartyType> BcmBcpResponsiblePartyTypes { get; }
        DbSet<BcmBcpScopeType> BcmBcpScopeTypes { get; }
        DbSet<BcmBcpPlanCommunicationChannel> BcmBcpPlanCommunicationChannels { get; }
        DbSet<BcmBcpRecoveryActivityStep> BcmBcpRecoveryActivitySteps { get; }
        DbSet<BcmBcpRecoveryStepTeam> BcmBcpRecoveryStepTeams { get; }
        DbSet<BcmBcpSupportingDocument> BcmBcpSupportingDocuments { get; }
        DbSet<BcmBcpInitialResponse> BcmBcpInitialResponses { get; }
        DbSet<BcmBcpResponsibleParty> BcmBcpResponsiblePartys { get; }
        DbSet<BcmBcpScope> BcmBcpScopes { get; }
        DbSet<BcmBcpCommunicationplan> BcmBcpCommunicationplans { get; }
        DbSet<BcmBcpTargetAudinace> BcmBcpTargetAudinaces { get; }
        DbSet<BcmBcpInternalBcmcontact> BcmBcpInternalBcmcontacts { get; }
        DbSet<BcmBcpVendorContact> BcmBcpVendorContacts { get; }
        DbSet<BcmBcpBcpotherContact> BcmBcpBcpotherContacts { get; }
        DbSet<BcmBcpRelatedExcersise> BcmBcpRelatedExcersises { get; }
        DbSet<BcmBcpReturnChecklist> BcmBcpReturnChecklists { get; }
        DbSet<BcmBcpReturnChecklistDetail> BcmBcpReturnChecklistDetails { get; }
        DbSet<BcmBcpRelatedPlan> BcmBcpRelatedPlans { get; }
        DbSet<BcmBcpCommunicationChannelsMode> BcmBcpCommunicationChannelsModes { get; }
        DbSet<BcmBcpCommunicationChannelsModesVw> BcmBcpCommunicationChannelsModesVw { get; }
        DbSet<BcmBcpInternalBcmcontactVw> BcmBcpInternalBcmcontactVw { get; }
        DbSet<BcmBcpRecoveryActivityPlansVw> BcmBcpRecoveryActivityPlansVw { get; }
        DbSet<BcmBcpRecoveryActivityStepsVw> BcmBcpRecoveryActivityStepsVw { get; }
        DbSet<BcmBcpRecoveryStepTeamsVw> BcmBcpRecoveryStepTeamsVw { get; }
        DbSet<BcmBcpRelatedExcersiseVw> BcmBcpRelatedExcersiseVw { get; }
        DbSet<BcmBcpRelatedPlansVw> BcmBcpRelatedPlansVw { get; }
        DbSet<BcmBcpSupportingDocumentsVw> BcmBcpSupportingDocumentsVw { get; }
        DbSet<BcmBcpTargetAudinaceVw> BcmBcpTargetAudinaceVw { get; }
        DbSet<BcmBcpVendorContactVw> BcmBcpVendorContactVw { get; }
        DbSet<BcmBcpResponsiblePartiesVw> BcmBcpResponsiblePartiesVw { get; }
        DbSet<BcmBcpEmergencyContact> BcmBcpEmergencyContacts { get; }
        DbSet<BcmBcpScopeApp> BcmBcpScopeApps { get; }
        DbSet<BcmBcpScopePro> BcmBcpScopePros { get; }
        DbSet<BcmBcpScopeVendor> BcmBcpScopeVendors { get; }
        DbSet<BcmBcpScopeServ> BcmBcpScopeServs { get; }
        DbSet<BcmBcpScopeAppVw> BcmBcpScopeAppVw { get; }
        DbSet<BcmBcpScopeProVw> BcmBcpScopeProVw { get; }
        DbSet<BcmBcpScopeServVw> BcmBcpScopeServVw { get; }
        DbSet<BcmBcpScopeVendorVw> BcmBcpScopeVendorVw { get; }
        #endregion

        #region ======= MTX ========================
        DbSet<BcmMtxMatrixServicesforBcrecovery> BcmMtxMatrixServicesforBcrecoverys { get; }
        DbSet<BcmMtxResourceMatrixItem> BcmMtxResourceMatrixItems { get; }
        DbSet<BcmMtxMatrixServicesforBcrecoveryVw> BcmMtxMatrixServicesforBcrecoveryVw { get; }
        DbSet<BcmMtxCommunicationMatrix> BcmMtxCommunicationMatrixs { get; }
        DbSet<BcmMtxOthersResourceMatrix> BcmMtxOthersResourceMatrixs { get; }
        DbSet<BcmMtxCompetenceMatrix> BcmMtxCompetenceMatrixs { get; }
        DbSet<BcmMtxCallTree> BcmMtxCallTrees { get; }
        DbSet<BcmMtxCommunicationMatrixVw> BcmMtxCommunicationMatrixVw { get; }
        DbSet<BcmMtxMasterDetail> BcmMtxMasterDetails { get; }
        DbSet<BcmMtxMasterDetailsVw> BcmMtxMasterDetailsVw { get; }

        #endregion ======= MTX ========================
        #region ======= IAP ========================
        DbSet<BcmIapAuditScheduleAuthor> BcmIapAuditScheduleAuthors { get; }
        DbSet<BcmIapAuditScheduleDate> BcmIapAuditScheduleDates { get; }
        DbSet<BcmIapAuditTrainingAttend> BcmIapAuditTrainingAttends { get; }
        DbSet<BcmIapAuditCheckList> BcmIapAuditCheckLists { get; }
        DbSet<BcmIapAuditDate> BcmIapAuditDates { get; }
        DbSet<BcmIapAuditPlan> BcmIapAuditPlans { get; }
        DbSet<BcmIapAuditschedule> BcmIapAuditschedules { get; }
        DbSet<BcmIapInternalauditor> BcmIapInternalauditors { get; }
        DbSet<BcmIapNcrauditor> BcmIapNcrauditors { get; }
        DbSet<BcmIapNonConfirmityCorrectiveAction> BcmIapNonConfirmityCorrectiveActions { get; }
        DbSet<BcmIapNonConfirmityReport> BcmIapNonConfirmityReports { get; }
        DbSet<BcmIapNonConfirmityRootCause> BcmIapNonConfirmityRootCauses { get; }
        DbSet<BcmIapAuditschedulevw> BcmIapAuditschedulevw { get; }
        DbSet<BcmIapAuditPlansDepartmentFunctionVw> BcmIapAuditPlansDepartmentFunctionVw { get; }
        DbSet<BcmIapNcrauditorsVw> BcmIapNcrauditorsVw { get; }
        DbSet<BcmIapAuditScheduleAuthorsVw> BcmIapAuditScheduleAuthorsVw { get; }
        DbSet<BcmIapAuditTrainingAttendVw> BcmIapAuditTrainingAttendVw { get; }
        DbSet<BcmIapInternalauditorsVw> BcmIapInternalauditorsVw { get; }
        DbSet<BcmIapNonConfirmityReportVw> BcmIapNonConfirmityReportVw { get; }
        DbSet<BcmIapNonConfirmityClosingNc> BcmIapNonConfirmityClosingNcs { get; }
        DbSet<BcmIapNcrauditorsClosing> BcmIapNcrauditorsClosings { get; }
        DbSet<BcmIapTrainingschedule> BcmIapTrainingschedules { get; }
        DbSet<BcmIapNonConfirmityCorrectiveActionsVw> BcmIapNonConfirmityCorrectiveActionsVw { get; }
        DbSet<BcmIapNonConfirmityClosingNcvw> BcmIapNonConfirmityClosingNcvw { get; }
        DbSet<BcmIapNcrauditorsClosingVw> BcmIapNcrauditorsClosingVw { get; }
        DbSet<BcmIapAuditPlanDepartment> BcmIapAuditPlanDepartments { get; }
        DbSet<BcmIapAuditPlanFunction> BcmIapAuditPlanFunctions { get; }
        DbSet<BcmIapAuditPlanFunctionVw> BcmIapAuditPlanFunctionVw { get; }
        DbSet<BcmIapAuditPlanDepartmentVw> BcmIapAuditPlanDepartmentVw { get; }
        DbSet<BcmIapFunctionDepartment> BcmIapFunctionDepartments { get; }

        #endregion ======= IAP ========================

        #region ============== CR  ===========================

        DbSet<BcmCrThreatsScenario> BcmCrThreatsScenarios { get; }
        DbSet<BcmCrThreatsClass> BcmCrThreatsClasses { get; }
        DbSet<BcmCrThreat> BcmCrThreats { get; }
        DbSet<BcmCrImpactsLookUp> BcmCrImpactsLookUps { get; }
        DbSet<BcmCrLikelyHoodLookUp> BcmCrLikelyHoodLookUps { get; }
        DbSet<BcmCrThreatsRiskAssessment> BcmCrThreatsRiskAssessments { get; }
        DbSet<BcmCrThreatsRiskAssessmentVw> BcmCrThreatsRiskAssessmentVws { get; }
        DbSet<BcmCrThreatsPlan> BcmCrThreatsPlans { get; }
        DbSet<BcmCrThreatsPlansVw> BcmCrThreatsPlansVws { get; }
        DbSet<BcmTeamType> BcmTeamTypes { get; }
        DbSet<BcmCrCrisisResponsePlan> BcmCrCrisisResponsePlans { get; }
        DbSet<BcmCrCrisesResponseTeam> BcmCrCrisesResponseTeams { get; }
        DbSet<BcmCrCrisesResponseTeamVw> BcmCrCrisesResponseTeamVws { get; }

        DbSet<BcmTeamMember> BcmTeamMembers { get; }
        DbSet<BcmTeamMemberVw> BcmTeamMemberVws { get; }
        DbSet<BcmTeamMembersRole> BcmTeamMembersRoles { get; }
        DbSet<BcmCrEmergencyContact> BcmCrEmergencyContacts { get; }
        DbSet<BcmCrEmergencyContactVw> BcmCrEmergencyContactVws { get; }
        DbSet<BcmCrResponseMeasure> BcmCrResponseMeasures { get; }
        DbSet<BcmCrResponseMeasuresVw> BcmCrResponseMeasuresVws { get; }
        DbSet<BcmCrPlanRecomendedFirstAid> BcmCrPlanRecomendedFirstAids { get; }
        DbSet<BcmCrPlanRecomendedFirstAidVw> BcmCrPlanRecomendedFirstAidVws { get; }
        DbSet<BcmCrPlanMap> BcmCrPlanMaps { get; }
        DbSet<BcmCrPlanMapsVw> BcmCrPlanMapsVws { get; }
        DbSet<BcmCrPlanAdditionDocSource> BcmCrPlanAdditionDocSources { get; }
        DbSet<BcmCrPlanAdditionDocSourcesVw> BcmCrPlanAdditionDocSourcesVws { get; }


        DbSet<BcmCrThreatVw> BcmCrThreatVws { get; }
       



        #endregion
        #region =============== Exercises ===============
        DbSet<BcmEtExercise> BcmEtExercises { get; }
        DbSet<BcmEtExercisesVw> BcmEtExercisesVws { get; }
        DbSet<BcmEtTestsType> BcmEtTestsTypes { get; }
        DbSet<BcmEtParticipanetsVendor> BcmEtParticipanetsVendors { get; }
        DbSet<BcmEtParticipanetsVendorsVw> BcmEtParticipanetsVendorsVws { get; }
        DbSet<BcmEtExercisesSuccessCriterion> BcmEtExercisesSuccessCriterions { get; }
        DbSet<BcmEtExercisesSuccessCriteriaVw> BcmEtExercisesSuccessCriteriaVws { get; }
        DbSet<BcmEtRelatedBcp> BcmEtRelatedBcps { get; }
        DbSet<BcmEtRelatedBcpVw> BcmEtRelatedBcpVws { get; }
        DbSet<BcmEtExercisesReport> BcmEtExercisesReports { get; }
        DbSet<BcmEtExercisesReportVw> BcmEtExercisesReportVws { get; }
        DbSet<BcmEtExercisesRecord> BcmEtExercisesRecords { get; }
        DbSet<BcmEtExercisesRecordVw> BcmEtExercisesRecordVws { get; }
        DbSet<BcmEtExercisesTestCalender> BcmEtExercisesTestCalenders { get; }
        DbSet<BcmEtCalenderYear> BcmEtCalenderYear { get; }
        DbSet<BcmEtExercisesTestCalenderVw> BcmEtExercisesTestCalenderVw { get; }
        DbSet<BcmEtTimeExercisesTestCalender> BcmEtTimeExercisesTestCalenders { get; }
        DbSet<BcmEtTableTopTestMethod> BcmEtTableTopTestMethods { get; }
        DbSet<BcmEtTableTopTestMethodVw> BcmEtTableTopTestMethodVws { get; }
        DbSet<BcmEtTableTopPersonsInvolved> BcmEtTableTopPersonsInvolveds { get; }
        DbSet<BcmEtTableTopPersonsInvolvedVw> BcmEtTableTopPersonsInvolvedVw { get; }
        DbSet<BcmEtTableTopMethodDeficiency> BcmEtTableTopMethodDeficiencies { get; }
        DbSet<BcmEtTableTopMethodDeficiencieVw> BcmEtTableTopMethodDeficiencieVw { get; }
        DbSet<BcmEtTableTopMethodVerification> BcmEtTableTopMethodVerifications { get; }
        DbSet<BcmEtTableTopMethodVerificationVw> BcmEtTableTopMethodVerificationVws { get; }

        DbSet<BcmEtTableTopMethodReviewComment> BcmEtTableTopMethodReviewComments { get; }
        DbSet<BcmEtTableTopMethodReviewCommentVw> BcmEtTableTopMethodReviewCommentVw { get; }
        DbSet<BcmEtTableTopRecoveryPlan> BcmEtTableTopRecoveryPlans { get; }

        DbSet<BcmEtSimulationTestMethod> BcmEtSimulationTestMethods { get; }
        DbSet<BcmEtSimulationTestMethodVw> BcmEtSimulationTestMethodVw { get; }
        DbSet<BcmEtRolePlayOutTeam> BcmEtRolePlayOutTeams { get; }

        DbSet<BcmEtRolePlayOutTeamVw> BcmEtRolePlayOutTeamVw { get; }

        DbSet<BcmEtControlActionTeam> BcmEtControlActionTeams { get; }
        DbSet<BcmEtControlActionTeamVw> BcmEtControlActionTeamVw { get; }
        DbSet<BcmEtRecoveryTeam> BcmEtRecoveryTeams { get; }
        DbSet<BcmEtRecoveryTeamVw> BcmEtRecoveryTeamVw { get; }

        DbSet<BcmEtExternalDependency> BcmEtExternalDependencys { get; }
        DbSet<BcmEtExternalDependenciesVw> BcmEtExternalDependenciesVw { get; }
        DbSet<BcmEtSequenceActionSimulation> BcmEtSequenceActionSimulations { get; }
        DbSet<BcmEtAnalysisSimulation> BcmEtAnalysisSimulations { get; }
        DbSet<BcmEtLessonsLearned> BcmEtLessonsLearneds { get; }

        DbSet<BcmEtSimTestChangeRecommendation> BcmEtSimTestChangeRecommendations { get; }

        DbSet<BcmEtSimtestReviewComment> BcmEtSimtestReviewComments { get; }
        DbSet<BcmEtSimtestReviewCommentVw> BcmEtSimtestReviewCommentVw { get; }

        DbSet<BcmPlanTestVw> BcmPlanTestVw { get; }
        //CHECK LIST EXERCISE
        DbSet<BcmEtCheckListExerciseMethod> BcmEtCheckListExerciseMethods { get; }
        DbSet<BcmEtCheckListExerciseMethodVw> BcmEtCheckListExerciseMethodVw { get; }
        DbSet<BcmEtCheckListItem> BcmEtCheckListItems { get; }
        DbSet<BcmEtCheckListExerciseChangeRecommendation> BcmEtCheckListExerciseChangeRecommendations { get; }
        DbSet<BcmEtCheckListExerciseReviewComment> BcmEtCheckListExerciseReviewComments { get; }
        DbSet<BcmEtCheckListExerciseReviewCommentVw> BcmEtCheckListExerciseReviewCommentVw { get; }

        //Call Tree EXERCISE

        DbSet<BcmEtCallTreeExerciseMethod> BcmEtCallTreeExerciseMethods { get; }
        DbSet<BcmEtCallTreeExerciseMethodVw> BcmEtCallTreeExerciseMethodVw { get; }
        DbSet<BcmEtCallTreeExerciseListum> BcmEtCallTreeExerciseListAs { get; }
        DbSet<BcmEtCallTreeExerciseListAVw> BcmEtCallTreeExerciseListAVw { get; }
        DbSet<BcmEtCallTreeExerciseListB> BcmEtCallTreeExerciseListBs { get; }
        DbSet<BcmEtCallTreeExerciseListBVw> BcmEtCallTreeExerciseListBVw { get; }

        DbSet<BcmEtCallTreeReviewComment> BcmEtCallTreeReviewComments { get; }
        DbSet<BcmEtCallTreeReviewCommentVw> BcmEtCallTreeReviewCommentVw { get; }
        DbSet<BcmEtTableTopRecoveryPlanVw> BcmEtTableTopRecoveryPlanVw { get; }
        #endregion

        #region ============ BCA ======================================================
        DbSet<BcmBcaImprovementActionPlan> BcmBcaImprovementActionPlans { get; }
        DbSet<BcmBcaImprovementActionPlanDetail> BcmBcaImprovementActionPlanDetails { get; }
        DbSet<BcmBcaImprovementActionPlanReviewer> BcmBcaImprovementActionPlanReviewers { get; }
        DbSet<BcmBcaImprovementActionPlanPrepare> BcmBcaImprovementActionPlanPrepares { get; }
        DbSet<BcmBcaCorrectiveActionProgressReport> BcmBcaCorrectiveActionProgressReports { get; }
        DbSet<BcmBcaImprovementActionPlanVw> BcmBcaImprovementActionPlanVw { get; }
        DbSet<BcmBcaImprovementActionPlanReviewersVw> BcmBcaImprovementActionPlanReviewersVw { get; }
        DbSet<BcmBcaImprovementActionPlanPrepareVw> BcmBcaImprovementActionPlanPrepareVw { get; }
        DbSet<BcmBcaImprovementActionPlanDetailsVw> BcmBcaImprovementActionPlanDetailsVw { get; }
        DbSet<BcmBcaCorrectiveActionProgressReportVw> BcmBcaCorrectiveActionProgressReportVw { get; }
        DbSet<BcmBcaCorrectiveActionMeetingAttendance> BcmBcaCorrectiveActionMeetingAttendances { get; }
        DbSet<BcmBcaCorrectiveActionFormItem> BcmBcaCorrectiveActionFormItems { get; }
        DbSet<BcmBcaCorrectiveActionForm> BcmBcaCorrectiveActionForms { get; }
        DbSet<BcmBcaCorrectiveActionMeetingAttendanceVw> BcmBcaCorrectiveActionMeetingAttendanceVw { get; }
        DbSet<BcmBcaCorrectiveActionFormItemsVw> BcmBcaCorrectiveActionFormItemsVw { get; }
        DbSet<BcmBcaCorrectiveActionsReposrtDetial> BcmBcaCorrectiveActionsReposrtDetials { get; }
        DbSet<BcmBcaCorrectiveActionFormVw> BcmBcaCorrectiveActionFormVw { get; }
        #endregion --------- End BCA ----------------------------------------------------

        #region ============ ITDRP ======================================================
        DbSet<BcmItdrpPlan> BcmItdrpPlans { get; }
        DbSet<BcmItdrpPlanVw> BcmItdrpPlanVw { get; }
        DbSet<BcmItdrpServicesandApp> BcmItdrpServicesandApps { get; }
        DbSet<BcmItdrpServicesAttribute> BcmItdrpServicesAttributes { get; }
        DbSet<BcmItdrpItlocation> BcmItdrpItlocations { get; }
        DbSet<BcmItdrpApprover> BcmItdrpApprovers { get; }
        DbSet<BcmItdrpReviewer> BcmItdrpReviewers { get; }
        DbSet<BcmItdrpVendor> BcmItdrpVendors { get; }
        DbSet<BcmItdrpTestPlanSchedule> BcmItdrpTestPlanSchedules { get; }
        DbSet<BcmItdrpRelatedPlan> BcmItdrpRelatedPlans { get; }
        DbSet<BcmItdrpRelatedDocument> BcmItdrpRelatedDocuments { get; }
        DbSet<BcmItdrpRecoveryTeamContact> BcmItdrpRecoveryTeamContacts { get; }
        DbSet<BcmItdrpRecoveryStep> BcmItdrpRecoverySteps { get; }
        DbSet<BcmItdrpPeriodicRecoverTestsType> BcmItdrpPeriodicRecoverTestsTypes { get; }
        DbSet<BcmItdrpPeriodicRecoverTest> BcmItdrpPeriodicRecoverTests { get; }
        DbSet<BcmItdrDocumentsVw> BcmItdrDocumentsVw { get; }
        DbSet<BcmItdrLocationsVw> BcmItdrLocationsVw { get; }
        DbSet<BcmItdrVendorsVw> BcmItdrVendorsVw { get; }
        DbSet<BcmItdrRecoveryTeamContactVw> BcmItdrRecoveryTeamContactVw { get; }
        DbSet<BcmItdrRelatedPlanVw> BcmItdrRelatedPlanVw { get; }
        DbSet<BcmItdrTestPlanScheduleVw> BcmItdrTestPlanScheduleVw { get; }
        DbSet<BcmItdrPeriodicRecoverTestsVw> BcmItdrPeriodicRecoverTestsVw { get; }
        DbSet<BcmExternalCommunicationChannel> BcmExternalCommunicationChannels { get; }
        DbSet<BcmItdrApproversVw> BcmItdrApproversVw { get; }
        DbSet<BcmItdrReviewersVw> BcmItdrReviewersVw { get; }
        DbSet<BcmItdrServicesandAppVw> BcmItdrServicesandAppVw { get; }
        DbSet<BcmItdrServicesAttributesVw> BcmItdrServicesAttributesVw { get; }
        DbSet<BcmItdrServicesandAttributesPlansVw> BcmItdrServicesandAttributesPlansVw { get; }
        DbSet<BcmItdrpPlanRelatedCriseEvent> BcmItdrpPlanRelatedCriseEvent { get; }
        #endregion --------- End ITDRP ----------------------------------------------------


        #region ============= FRP =============

        DbSet<BcmFrpInternalDependency> BcmFrpInternalDependencies { get; }
        DbSet<BcmFrpInternalDependencyVw> BcmFrpInternalDependencyVw { get; }
        DbSet<BcmFrpRecoveryLocation> BcmFrpRecoveryLocations { get; }
        DbSet<BcmFrpRecoveryLocationsVw> BcmFrpRecoveryLocationsVw { get; }
        DbSet<BcmFrpRegulatoryReport> BcmFrpRegulatoryReports { get; }
        DbSet<BcmFrpResourcesRequired> BcmFrpResourcesRequireds { get; }
        DbSet<BcmFrpResourcesRequiredVw> BcmFrpResourcesRequiredVw { get; }
        DbSet<BcmFrpReuqiredDocument> BcmFrpReuqiredDocuments { get; }
        DbSet<BcmFrpReuqiredDocumentsVw> BcmFrpReuqiredDocumentsVw { get; }

        DbSet<BcmFrpScenarioActivity> BcmFrpScenarioActivities { get; }
        DbSet<BcmFrpScenarioActivitiesVw> BcmFrpScenarioActivitiesVws { get; }
        DbSet<BcmFrpRecoveryScenario> BcmFrpRecoveryScenarios { get; }
        DbSet<BcmFrpRecoveryScenariosVw> BcmFrpRecoveryScenariosVws { get; }
        DbSet<BcmFrpRecordsFile> BcmFrpRecordsFiles { get; }

        DbSet<BcmFrpRecordsFilesVw> BcmFrpRecordsFilesVw { get; }

        DbSet<BcmFrpPreRequisiteChecklist> BcmFrpPreRequisiteChecklists { get; }
        DbSet<BcmFrpPreRequisiteChecklistVw> BcmFrpPreRequisiteChecklistVw { get; }
        DbSet<BcmFrpRelatedFunction> BcmFrpRelatedFunctions { get; }
        DbSet<BcmFrpRelatedFunctionsVw> BcmFrpRelatedFunctionsVws { get; }
        DbSet<BcmFrpRecoveryTeam> BcmFrpRecoveryTeams { get; }
        DbSet<BcmFrpRecoveryTeamsVw> BcmFrpRecoveryTeamsVw { get; }
        DbSet<BcmFrpExternalDependency> BcmFrpExternalDependencies { get; }
        DbSet<BcmFrpExternalDependencyVw> BcmFrpExternalDependencyVw { get; }
        DbSet<BcmFrpFunctionProcess> BcmFrpFunctionProcesses { get; }
        DbSet<BcmFrpFunctionProcessVw> BcmFrpFunctionProcessVws { get; }

        DbSet<BcmFrpRecoverPlan> BcmFrpRecoverPlans { get; }
        DbSet<BcmFrpRecoverPlanVw> BcmFrpRecoverPlanVw { get; }
        DbSet<BcmFrpInternalContactList> BcmFrpInternalContactLists { get; }
        DbSet<BcmFrpExternalContactList> BcmFrpExternalContactLists { get; }
        DbSet<BcmFrpResource> BcmFrpResources { get; }
        DbSet<BcmFrpFunctionsContact> BcmFrpFunctionsContacts { get; }
        DbSet<BcmFrpExternalContactListVw> BcmFrpExternalContactListVw { get; }
        DbSet<BcmFrpInternalContactListVw> BcmFrpInternalContactListVw { get; }
        DbSet<BcmFrpFunctionsContactVw> BcmFrpFunctionsContactVw { get; }








        #endregion


        #region ================= WCP ===================

        DbSet<BcmWcpCommMapsFact> BcmWcpCommMapsFacts { get; }
        DbSet<BcmWcpCommMapsFactsVw> BcmWcpCommMapsFactsVws { get; }
        DbSet<BcmWcpCommMapsSubFact> BcmWcpCommMapsSubFacts { get; }
        DbSet<BcmWcpCommMapsSubFactsVw> BcmWcpCommMapsSubFactsVws { get; }
        DbSet<BcmWcpCommunicationEntity> BcmWcpCommunicationEntities { get; }
        DbSet<BcmWcpCommunicationEntityVw> BcmWcpCommunicationEntityVws { get; }
        DbSet<BcmWcpCommunicationMap> BcmWcpCommunicationMaps { get; }
        DbSet<BcmWcpCommunicationMapsVw> BcmWcpCommunicationMapsVws { get; }
        DbSet<BcmWcpInformationType> BcmWcpInformationTypes { get; }
        DbSet<BcmWcpCommunicationStructure> BcmWcpCommunicationStructures { get; }
        DbSet<BcmWcpCommunicationStructureVw> BcmWcpCommunicationStructureVws { get; }
        DbSet<BcmWcpExternalCommunication> BcmWcpExternalCommunications { get; }
        DbSet<BcmWcpExternalCommunicationVw> BcmWcpExternalCommunicationVws { get; }
        DbSet<BcmTargetAudianceType> BcmTargetAudianceTypes { get; }
        DbSet<BcmSocialMedia> BcmSocialMedias { get; }
        DbSet<BcmModeOfCommunication> BcmModeOfCommunications { get; }
        DbSet<BcmMediaAgency> BcmMediaAgencies { get; }
        DbSet<BcmWcpRelatedPlansVw> BcmWcpRelatedPlansVws { get; }
        DbSet<BcmWcpRelatedPlan> BcmWcpRelatedPlans { get; }
        DbSet<BcmWcpRelatedDocuementsVw> BcmWcpRelatedDocuementsVws { get; }
        DbSet<BcmWcpRelatedDocuement> BcmWcpRelatedDocuements { get; }
        DbSet<BcmWcpRecordsDocsVw> BcmWcpRecordsDocsVws { get; }
        DbSet<BcmWcpRecordsDoc> BcmWcpRecordsDocs { get; }
        DbSet<BcmWcpWcplan> BcmWcpWcplans { get; }
        DbSet<BcmWcpMediaPressReleaseType> BcmWcpMediaPressReleaseTypes { get; }
        DbSet<BcmWcpMediaCommunicationDuringCrisesVw> BcmWcpMediaCommunicationDuringCrisesVws { get; }
        DbSet<BcmWcpMediaCommunicationDuringCrises> BcmWcpMediaCommunicationDuringCrises { get; }
        DbSet<BcmWcpEmployeeCommunicationDuringCrisesVw> BcmWcpEmployeeCommunicationDuringCrisesVws { get; }
        DbSet<BcmWcpEmployeeCommunicationDuringCrises> BcmWcpEmployeeCommunicationDuringCrises { get; }
        DbSet<BcmWcpExternalStakeholdersCommDuringCrises> BcmWcpExternalStakeholdersCommDuringCrises { get; }
        DbSet<BcmWcpExternalStakeholdersCommDuringCrisesVw> BcmWcpExternalStakeholdersCommDuringCrisesVws { get; }
        DbSet<BcmWcpExternalStakeholdersCommAfterCrises> BcmWcpExternalStakeholdersCommAfterCrises { get; }
        DbSet<BcmWcpExternalStakeholdersCommAfterCrisesVw> BcmWcpExternalStakeholdersCommAfterCrisesVws { get; }
        DbSet<BcmWcpSocialMediaCommunicationDuringCrisesVw> BcmWcpSocialMediaCommunicationDuringCrisesVws { get; }
        DbSet<BcmWcpSocialMediaCommunicationDuringCrises> BcmWcpSocialMediaCommunicationDuringCrises { get; }







        #endregion




        #region =================CDI================


        DbSet<BcmCdiMasterListofRecordsItVw> BcmCdiMasterListofRecordsItVws { get; }
        DbSet<BcmCdiMasterListofRecordsIt> BcmCdiMasterListofRecordsIts { get; }
        DbSet<BcmCdiApprovingAuthorityVw> BcmCdiApprovingAuthorityVws { get; }
        DbSet<BcmCdiApprovingAuthority> BcmCdiApprovingAuthorities { get; }
        DbSet<BcmCdiReviewingAuthorityVw> BcmCdiReviewingAuthorityVws { get; }
        DbSet<BcmCdiReviewingAuthority> BcmCdiReviewingAuthorities { get; }
        DbSet<BcmCdiMasterListDocumentsVw> BcmCdiMasterListDocumentsVws { get; }
        DbSet<BcmCdiMasterListDocument> BcmCdiMasterListDocuments { get; }
        DbSet<BcmCdiEffectedDocumentsWithChangeVw> BcmCdiEffectedDocumentsWithChangeVws { get; }
        DbSet<BcmCdiEffectedDocumentsWithChange> BcmCdiEffectedDocumentsWithChanges { get; }
        DbSet<BcmCdiDocumentChangeRequestVw> BcmCdiDocumentChangeRequestVws { get; }
        DbSet<BcmCdiDocumentChangeRequest> BcmCdiDocumentChangeRequests { get; }
        DbSet<BcmCdiActionTakenbyQualityTeamVw> BcmCdiActionTakenbyQualityTeamVws { get; }
        DbSet<BcmCdiActionTakenbyQualityTeam> BcmCdiActionTakenbyQualityTeams { get; }
        DbSet<BcmCdiDocumentsType> BcmCdiDocumentsTypes { get; }


        #endregion

        #region =====================Risk===============================
        DbSet<BcmRisk> BcmRisks { get; }
        DbSet<BcmRiskIndividualOwner> BcmRiskIndividualOwners { get; }
        DbSet<BcmRiskContextCategory> BcmRiskContextCategorys { get; }
        DbSet<BcmRiskInterestedPartiesType> BcmRiskInterestedPartiesTypes { get; }
        DbSet<BcmRiskImpactsCategory> BcmRiskImpactsCategorys { get; }
        DbSet<BcmRiskMitigationPlanStatus> BcmRiskMitigationPlanStatuss { get; }
        DbSet<BcmRiskEffectivness> BcmRiskEffectivness { get; }
        DbSet<BcmRiskControlType> BcmRiskControlTypes { get; }
        DbSet<BcmRiskTreatmentStatus> BcmRiskTreatmentStatus { get; }
        DbSet<BcmRiskControlMethod> BcmRiskControlMethods { get; }
        DbSet<BcmRiskDepartmentOwner> BcmRiskDepartmentOwners { get; }
        DbSet<BcmRiskAssessment> BcmRiskAssessments { get; }
        DbSet<BcmRiskRelatedDocument> BcmRiskRelatedDocuments { get; }
        DbSet<BcmRiskImpact> BcmRiskImpacts { get; }
        DbSet<BcmRiskInterestedParty> BcmRiskInterestedPartys { get; }
        DbSet<BcmRiskControl> BcmRiskControls { get; }
        DbSet<BcmRiskMitigation> BcmRiskMitigations { get; }
        DbSet<BcmRiskAcceptanceType> BcmRiskAcceptanceTypes { get; }
        DbSet<BcmRiskTreatment> BcmRiskTreatments { get; }
        DbSet<BcmRiskTreatmentSupportingDoc> BcmRiskTreatmentSupportingDocs { get; }
        DbSet<BcmRiskImpactScore> BcmRiskImpactScores { get; }
        DbSet<BcmRiskLikelyhood> BcmRiskLikelyhoods { get; }
        DbSet<BcmRiskTreatmentFollowUp> BcmRiskTreatmentFollowUps { get; }
        DbSet<BcmRiskRelatedPolicy> BcmRiskRelatedPolicys { get; }
        DbSet<BcmRiskRelatedProcess> BcmRiskRelatedProcess { get; }
        DbSet<BcmRiskDepartmentOwnerVw> BcmRiskDepartmentOwnerVw { get; }
        DbSet<BcmRiskRelatedDocumentsVw> BcmRiskRelatedDocumentsVw { get; }
        DbSet<BcmRiskRelatedPolicyVw> BcmRiskRelatedPolicyVw { get; }
        DbSet<BcmRiskRelatedProcessVw> BcmRiskRelatedProcessVw { get; }
        DbSet<BcmRiskIndividualOwnerVw> BcmRiskIndividualOwnerVw { get; }
        DbSet<BcmRiskTreatmentSupportingDocsVw> BcmRiskTreatmentSupportingDocsVw { get; }
        DbSet<BcmRiskTreatmentFollowUpVw> BcmRiskTreatmentFollowUpVw { get; }
        DbSet<BcmRiskRating> BcmRiskRatings { get; }
        DbSet<BcmRiskTreatmentVw> BcmRiskTreatmentVw { get; }
        DbSet<BcmRiskControlsVw> BcmRiskControlsVw { get; }
        DbSet<BcmRiskImpactVw> BcmRiskImpactVw { get; }
        DbSet<BcmRiskMitigationVw> BcmRiskMitigationVw { get; }
        DbSet<BcmRisksVw> BcmRisksVw { get; }
        DbSet<BcmRiskInterestedPartiesVw> BcmRiskInterestedPartiesVw { get; }
        DbSet<BcmRiskMatrix> BcmRiskMatrixs { get; }
        DbSet<BcmRiskMatrixVw> BcmRiskMatrixVw { get; }

        #endregion

        #region====================ATP + COP===============================
        DbSet<BcmAtpTypeoftraining> BcmAtpTypeoftrainings { get; }
        DbSet<BcmAtpTraining> BcmAtpTrainings { get; }
        DbSet<BcmAtpTrainingVw> BcmAtpTrainingVw { get; }
        DbSet<BcmCopOutsourcingproposal> BcmCopOutsourcingproposals { get; }
        DbSet<BcmCopServiceProviderAssessmentChecklist> BcmCopServiceProviderAssessmentChecklists { get; }
        DbSet<BcmCopServiceProviderBcpassessmentChecklist> BcmCopServiceProviderBcpassessmentChecklists { get; }
        DbSet<BcmCopExternalServiceProvider> BcmCopExternalServiceProviders { get; }
        DbSet<BcmCopOutsourcingproposalVw> BcmCopOutsourcingproposalVw { get; }
        DbSet<BcmCopServiceProviderAssessmentChecklistVw> BcmCopServiceProviderAssessmentChecklistVw { get; }
        DbSet<BcmCopExternalServiceProvidersVw> BcmCopExternalServiceProvidersVw { get; }
        DbSet<BcmCopProposalParticular> BcmCopProposalParticulars { get; }
        DbSet<BcmCopOthersParticular> BcmCopOthersParticulars { get; }
        DbSet<BcmCopProposalParticularsDoc> BcmCopProposalParticularsDocs { get; }
        DbSet<BcmCopProposalParticularsDocVw> BcmCopProposalParticularsDocVw { get; }
        #endregion================================================



        #region ================================ CM =========================
        DbSet<BcmCmRequest> BcmCmRequests { get; }
        DbSet<BcmCmApprovalVw> BcmCmApprovalVw { get; }
        DbSet<BcmCmRequestVw> BcmCmRequestVw { get; }
        DbSet<BcmCmApproval> BcmCmApprovals { get; }
        DbSet<BcmCmChangeRequestImpactAnalysis> BcmCmChangeRequestImpactAnalysis { get; }
        DbSet<BcmCmChangeRequestImpactAnalysisVw> BcmCmChangeRequestImpactAnalysisVw { get; }

        DbSet<BcmCmAffectedDocument> BcmCmAffectedDocuments { get; }
        DbSet<BcmCmApprovalSate> BcmCmApprovalSates { get; }
        DbSet<BcmCmRequiredActionPlan> BcmCmRequiredActionPlan { get; }
        DbSet<BcmCmActionPlanDetail> BcmCmActionPlanDetails { get; }
        DbSet<BcmCmChangeExecutionRecord> BcmCmChangeExecutionRecords { get; }
        DbSet<BcmCmChangeExecutionRecordVw> BcmCmChangeExecutionRecordVw { get; }
        DbSet<BcmCmAffectedDocumentVw> BcmCmAffectedDocumentVw { get; }
        DbSet<BcmCmStagesRequest> BcmCmStagesRequests { get; }
        DbSet<RequestDetailsVw> RequestDetailsVw { get; }
        DbSet<BcmCmSkillsRequired> BcmCmSkillsRequired { get; }

        DbSet<BcmCmActionPlanDetailsVw> BcmCmActionPlanDetailsVw { get; }
         DbSet<BcmCmSkillsRequiredVw> BcmCmSkillsRequiredVw { get; }
         DbSet<BcmCmRequestResourceRequirementVw> BcmCmRequestResourceRequirementVw { get; }
        #endregion


        #endregion


        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}

