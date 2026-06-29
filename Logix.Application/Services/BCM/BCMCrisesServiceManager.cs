using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Interfaces.IServices.BCM.Crises;

namespace Logix.Application.Services.BCM.Crises
{
    public class BCMCrisesServiceManager : IBCMCrisesServiceManager
    {

        private readonly IBcmCmpAssetTypeService _bcmCmpAssetTypeService;



        private readonly IBcmCmpCriseEventService _bcmCmpCriseEventService;
        private readonly IBcmCmpCasueService _bcmCmpCasueService;
        private readonly IBcmCmpImpcatedLocationsByEventService _bcmCmpImpcatedLocationsByEventService;
        private readonly IBcmCmpImpcatedProcessesByEventService _bcmCmpImpcatedProcessesByEventService;
        private readonly IBcmCmpImpcatedEmpByEventService _bcmCmpImpcatedEmpByEventService;
        private readonly IBcmCmpCrisisManagementPlanService _bcmCmpCrisisManagementPlanService;
        private readonly IBcmCmpImpcatedVendorsByEventService _bcmCmpImpcatedVendorsByEventService;
        private readonly IBcmCmpCrisesEventTeamService _bcmCmpCrisesEventTeamService;
        private readonly IBcmCmpPlanTeamService _bcmCmpPlanTeamService;
        private readonly IBcmCmpDamageAssetAssessmentService _bcmCmpDamageAssetAssessmentService;
        private readonly IBcmCmpCommandCenterService _bcmCmpCommandCenterService;
        private readonly IBcmCmpCommandCenterPlandService _bcmCmpCommandCenterPlandService;
        private readonly IBcmCmpCommunicationChannelService _bcmCmpCommunicationChannelService;
        private readonly IBcmCmpRelatedComuncationPlanService _bcmCmpRelatedComuncationPlanService;
        private readonly IBcmCmpQualitativeAssessmentCheckListService _bcmCmpQualitativeAssessmentCheckListService;
        private readonly IBcmCmpExternalVendorCommuncationService _bcmCmpExternalVendorCommuncationService;
        private readonly IBcmCmpCrisesImproveRecomendationService _bcmCmpCrisesImproveRecomendationService;
        private readonly IBcmCmpSetupCommandCenterService _bcmCmpSetupCommandCenterService;
        private readonly IBcmCmpTestsExerciseService _bcmCmpTestsExerciseService;
        private readonly IBcmCmpCriseTypeService _bcmCmpCriseTypeService;
        private readonly IBcmCmpImpcatedApplicationService _bcmCmpImpcatedApplicationService;
        private readonly IBcmCmpDamagedAssetsDetailService _bcmCmpDamagedAssetsDetailService;
        private readonly IBcmCmpCrisisEventManagementPlanService _bcmCmpCrisisEventManagementPlanService;
        private readonly IBcmCmpTargetAudianceTypeService _bcmCmpTargetAudianceTypeService;
        private readonly IBcmCmpWarningandCommunicatioPlanService _bcmCmpWarningandCommunicatioPlanService;
        private readonly IBcmCmpOtherRequiredPlansActivatedPlanService _bcmCmpOtherRequiredPlansActivatedPlanService;
        private readonly IBcmCmpQualitativeAssessmentCheckListItemService _bcmCmpQualitativeAssessmentCheckListItemService;
        private readonly IBcmCmpCommunicationChannelsTargetAudianceTypeService _bcmCmpCommunicationChannelsTargetAudianceTypeService;
        private readonly IBcmCmpRelatedCrisesResponsePlanService bcmCmpRelatedCrisesResponsePlanService;



        public BCMCrisesServiceManager(IBcmCmpCriseEventService bcmCmpCriseEventService

            , IBcmCmpAssetTypeService bcmCmpAssetTypeService
         

            , IBcmCmpCasueService bcmCmpCasueService
            , IBcmCmpImpcatedLocationsByEventService bcmCmpImpcatedLocationsByEventService
            , IBcmCmpImpcatedProcessesByEventService bcmCmpImpcatedProcessesByEventService
            , IBcmCmpImpcatedEmpByEventService bcmCmpImpcatedEmpByEventService
            , IBcmCmpCrisisManagementPlanService bcmCmpCrisisManagementPlanService
            , IBcmCmpImpcatedVendorsByEventService bcmCmpImpcatedVendorsByEventService
            , IBcmCmpCrisesEventTeamService bcmCmpCrisesEventTeamService
            , IBcmCmpPlanTeamService bcmCmpPlanTeamService
            , IBcmCmpDamageAssetAssessmentService bcmCmpDamageAssetAssessmentService
            , IBcmCmpCommandCenterService bcmCmpCommandCenterService
            , IBcmCmpCommandCenterPlandService bcmCmpCommandCenterPlandService
            , IBcmCmpCommunicationChannelService bcmCmpCommunicationChannelService
            , IBcmCmpRelatedComuncationPlanService bcmCmpRelatedComuncationPlanService
            , IBcmCmpQualitativeAssessmentCheckListService bcmCmpQualitativeAssessmentCheckListService
            , IBcmCmpExternalVendorCommuncationService bcmCmpExternalVendorCommuncationService
            , IBcmCmpCrisesImproveRecomendationService bcmCmpCrisesImproveRecomendationService
            , IBcmCmpSetupCommandCenterService bcmCmpSetupCommandCenterService
            , IBcmCmpTestsExerciseService bcmCmpTestsExerciseService
            , IBcmCmpRelatedCrisesResponsePlanService bcmCmpRelatedCrisesResponsePlanService,
            IBcmCmpCriseTypeService bcmCmpCriseTypeService,
            IBcmCmpImpcatedApplicationService bcmCmpImpcatedApplicationService,
            IBcmCmpDamagedAssetsDetailService bcmCmpDamagedAssetsDetailService,
            IBcmCmpCrisisEventManagementPlanService bcmCmpCrisisEventManagementPlanService,
            IBcmCmpTargetAudianceTypeService bcmCmpTargetAudianceTypeService,
            IBcmCmpWarningandCommunicatioPlanService bcmCmpWarningandCommunicatioPlanService,
            IBcmCmpOtherRequiredPlansActivatedPlanService bcmCmpOtherRequiredPlansActivatedPlanService,
            IBcmCmpQualitativeAssessmentCheckListItemService bcmCmpQualitativeAssessmentCheckListItemService,
            IBcmCmpCommunicationChannelsTargetAudianceTypeService bcmCmpCommunicationChannelsTargetAudianceTypeService)
        {



            this._bcmCmpAssetTypeService = bcmCmpAssetTypeService;


            this._bcmCmpCriseEventService = bcmCmpCriseEventService;
            this._bcmCmpCasueService = bcmCmpCasueService;
            this._bcmCmpImpcatedLocationsByEventService = bcmCmpImpcatedLocationsByEventService;
            this._bcmCmpImpcatedProcessesByEventService = bcmCmpImpcatedProcessesByEventService;
            this._bcmCmpImpcatedEmpByEventService = bcmCmpImpcatedEmpByEventService;
            this._bcmCmpCrisisManagementPlanService = bcmCmpCrisisManagementPlanService;
            this._bcmCmpImpcatedVendorsByEventService = bcmCmpImpcatedVendorsByEventService;
            this._bcmCmpCrisesEventTeamService = bcmCmpCrisesEventTeamService;
            this._bcmCmpPlanTeamService = bcmCmpPlanTeamService;
            this._bcmCmpDamageAssetAssessmentService = bcmCmpDamageAssetAssessmentService;
            this._bcmCmpCommandCenterService = bcmCmpCommandCenterService;
            this._bcmCmpCommandCenterPlandService = bcmCmpCommandCenterPlandService;
            this._bcmCmpCommunicationChannelService = bcmCmpCommunicationChannelService;
            this._bcmCmpRelatedComuncationPlanService = bcmCmpRelatedComuncationPlanService;
            this._bcmCmpQualitativeAssessmentCheckListService = bcmCmpQualitativeAssessmentCheckListService;
            this._bcmCmpExternalVendorCommuncationService = bcmCmpExternalVendorCommuncationService;
            this._bcmCmpCrisesImproveRecomendationService = bcmCmpCrisesImproveRecomendationService;
            this._bcmCmpSetupCommandCenterService = bcmCmpSetupCommandCenterService;
            this._bcmCmpTestsExerciseService = bcmCmpTestsExerciseService;
            //this._bcmCmpRelatedCrisesResponsePlanService = _bcmCmpRelatedCrisesResponsePlanService;
            this._bcmCmpCriseTypeService = bcmCmpCriseTypeService;
            this._bcmCmpImpcatedApplicationService = bcmCmpImpcatedApplicationService;
            this._bcmCmpDamagedAssetsDetailService = bcmCmpDamagedAssetsDetailService;
            this._bcmCmpCrisisEventManagementPlanService = bcmCmpCrisisEventManagementPlanService;
            this._bcmCmpTargetAudianceTypeService = bcmCmpTargetAudianceTypeService;
            this._bcmCmpWarningandCommunicatioPlanService = bcmCmpWarningandCommunicatioPlanService;
            this._bcmCmpOtherRequiredPlansActivatedPlanService = bcmCmpOtherRequiredPlansActivatedPlanService;
            this._bcmCmpQualitativeAssessmentCheckListItemService = bcmCmpQualitativeAssessmentCheckListItemService;
            this._bcmCmpCommunicationChannelsTargetAudianceTypeService = bcmCmpCommunicationChannelsTargetAudianceTypeService;
            this.bcmCmpRelatedCrisesResponsePlanService = bcmCmpRelatedCrisesResponsePlanService;
        }

        public IBcmCmpAssetTypeService BcmCmpAssetTypeService => _bcmCmpAssetTypeService;





        public IBcmCmpCriseEventService BcmCmpCriseEventService => _bcmCmpCriseEventService;

        public IBcmCmpCasueService BcmCmpCasueService => _bcmCmpCasueService;

        public IBcmCmpImpcatedLocationsByEventService BcmCmpImpcatedLocationsByEventService => _bcmCmpImpcatedLocationsByEventService;

        public IBcmCmpImpcatedProcessesByEventService BcmCmpImpcatedProcessesByEventService => _bcmCmpImpcatedProcessesByEventService;

        public IBcmCmpImpcatedEmpByEventService BcmCmpImpcatedEmpByEventService => _bcmCmpImpcatedEmpByEventService;

        public IBcmCmpCrisisManagementPlanService BcmCmpCrisisManagementPlanService => _bcmCmpCrisisManagementPlanService;

        public IBcmCmpImpcatedVendorsByEventService BcmCmpImpcatedVendorsByEventService => _bcmCmpImpcatedVendorsByEventService;

        public IBcmCmpCrisesEventTeamService BcmCmpCrisesEventTeamService => _bcmCmpCrisesEventTeamService;

        public IBcmCmpPlanTeamService BcmCmpPlanTeamService => _bcmCmpPlanTeamService;
        public IBcmCmpRelatedCrisesResponsePlanService BcmCmpRelatedCrisesResponsePlanService => bcmCmpRelatedCrisesResponsePlanService;
       

        public IBcmCmpDamageAssetAssessmentService BcmCmpDamageAssetAssessmentService => _bcmCmpDamageAssetAssessmentService;

        public IBcmCmpCommandCenterService BcmCmpCommandCenterService => _bcmCmpCommandCenterService;

        public IBcmCmpCommandCenterPlandService BcmCmpCommandCenterPlandService => _bcmCmpCommandCenterPlandService;

        public IBcmCmpCommunicationChannelService BcmCmpCommunicationChannelService => _bcmCmpCommunicationChannelService;

        public IBcmCmpRelatedComuncationPlanService BcmCmpRelatedComuncationPlanService => _bcmCmpRelatedComuncationPlanService;

        public IBcmCmpQualitativeAssessmentCheckListService BcmCmpQualitativeAssessmentCheckListService => _bcmCmpQualitativeAssessmentCheckListService;

        public IBcmCmpExternalVendorCommuncationService BcmCmpExternalVendorCommuncationService => _bcmCmpExternalVendorCommuncationService;

        public IBcmCmpCrisesImproveRecomendationService BcmCmpCrisesImproveRecomendationService => _bcmCmpCrisesImproveRecomendationService;

        public IBcmCmpSetupCommandCenterService BcmCmpSetupCommandCenterService => _bcmCmpSetupCommandCenterService;

        public IBcmCmpTestsExerciseService BcmCmpTestsExerciseService => _bcmCmpTestsExerciseService;

        public IBcmCmpCriseTypeService BcmCmpCriseTypeService => _bcmCmpCriseTypeService;

        public IBcmCmpImpcatedApplicationService BcmCmpImpcatedApplicationService => _bcmCmpImpcatedApplicationService;

        public IBcmCmpDamagedAssetsDetailService BcmCmpDamagedAssetsDetailService => _bcmCmpDamagedAssetsDetailService;

        public IBcmCmpCrisisEventManagementPlanService BcmCmpCrisisEventManagementPlanService => _bcmCmpCrisisEventManagementPlanService;

        public IBcmCmpTargetAudianceTypeService BcmCmpTargetAudianceTypeService => _bcmCmpTargetAudianceTypeService;

        public IBcmCmpWarningandCommunicatioPlanService BcmCmpWarningandCommunicatioPlanService => _bcmCmpWarningandCommunicatioPlanService;

        public IBcmCmpOtherRequiredPlansActivatedPlanService BcmCmpOtherRequiredPlansActivatedPlanService => _bcmCmpOtherRequiredPlansActivatedPlanService;

        public IBcmCmpQualitativeAssessmentCheckListItemService BcmCmpQualitativeAssessmentCheckListItemService => _bcmCmpQualitativeAssessmentCheckListItemService;

        public IBcmCmpCommunicationChannelsTargetAudianceTypeService BcmCmpCommunicationChannelsTargetAudianceTypeService => _bcmCmpCommunicationChannelsTargetAudianceTypeService;

    }
}
