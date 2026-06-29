using Logix.Application.Interfaces.IServices.BCM.Crises;

namespace Logix.Application.Interfaces.IServices.BCM
{
    public interface IBCMCrisesServiceManager
    {


        IBcmCmpAssetTypeService BcmCmpAssetTypeService { get; }

        IBcmCmpCriseEventService BcmCmpCriseEventService { get; }

        IBcmCmpCasueService BcmCmpCasueService { get; }

        IBcmCmpImpcatedLocationsByEventService BcmCmpImpcatedLocationsByEventService { get; }

        IBcmCmpImpcatedProcessesByEventService BcmCmpImpcatedProcessesByEventService { get; }

        IBcmCmpImpcatedEmpByEventService BcmCmpImpcatedEmpByEventService { get; }

        IBcmCmpCrisisManagementPlanService BcmCmpCrisisManagementPlanService { get; }

        IBcmCmpImpcatedVendorsByEventService BcmCmpImpcatedVendorsByEventService { get; }
        IBcmCmpImpcatedApplicationService BcmCmpImpcatedApplicationService { get; }

        IBcmCmpCrisesEventTeamService BcmCmpCrisesEventTeamService { get; }

        IBcmCmpPlanTeamService BcmCmpPlanTeamService { get; }

        IBcmCmpDamageAssetAssessmentService BcmCmpDamageAssetAssessmentService { get; }

        IBcmCmpCommandCenterService BcmCmpCommandCenterService { get; }
        IBcmCmpCommandCenterPlandService BcmCmpCommandCenterPlandService { get; }
        IBcmCmpCommunicationChannelService BcmCmpCommunicationChannelService { get; }
        IBcmCmpRelatedComuncationPlanService BcmCmpRelatedComuncationPlanService { get; }

        IBcmCmpQualitativeAssessmentCheckListService BcmCmpQualitativeAssessmentCheckListService { get; }

        IBcmCmpQualitativeAssessmentCheckListItemService BcmCmpQualitativeAssessmentCheckListItemService { get; }

        IBcmCmpExternalVendorCommuncationService BcmCmpExternalVendorCommuncationService { get; }

        IBcmCmpCrisesImproveRecomendationService BcmCmpCrisesImproveRecomendationService { get; }
        IBcmCmpSetupCommandCenterService BcmCmpSetupCommandCenterService { get; }
        IBcmCmpTestsExerciseService BcmCmpTestsExerciseService { get; }
        IBcmCmpCriseTypeService BcmCmpCriseTypeService { get; }
        IBcmCmpDamagedAssetsDetailService BcmCmpDamagedAssetsDetailService { get; }
		

        IBcmCmpCrisisEventManagementPlanService BcmCmpCrisisEventManagementPlanService { get; }
        IBcmCmpTargetAudianceTypeService BcmCmpTargetAudianceTypeService { get; }

        IBcmCmpWarningandCommunicatioPlanService BcmCmpWarningandCommunicatioPlanService { get; }
        IBcmCmpOtherRequiredPlansActivatedPlanService BcmCmpOtherRequiredPlansActivatedPlanService { get; }
        IBcmCmpCommunicationChannelsTargetAudianceTypeService BcmCmpCommunicationChannelsTargetAudianceTypeService { get; }
		IBcmCmpRelatedCrisesResponsePlanService BcmCmpRelatedCrisesResponsePlanService { get; }
    }

}
