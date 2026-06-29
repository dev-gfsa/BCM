using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Application.Interfaces.IServices.BCM.Crises;

namespace Logix.Application.Interfaces.IRepositories.BCM
{
    public interface IBCMCrisesRepositoryManager
    {


        IBcmCmpAssetTypeRepository BcmCmpAssetTypeRepository { get; }





        IBcmCmpCriseEventRepository BcmCmpCriseEventRepository { get; }

        IBcmCmpCasueRepository BcmCmpCasueRepository { get; }

        IBcmCmpImpcatedLocationsByEventRepository BcmCmpImpcatedLocationsByEventRepository { get; }
        IBcmCmpImpcatedProcessesByEventRepository BcmCmpImpcatedProcessesByEventRepository { get; }

        IBcmCmpImpcatedEmpByEventRepository BcmCmpImpcatedEmpByEventRepository { get; }
        IBcmCmpCrisisManagementPlanRepository BcmCmpCrisisManagementPlanRepository { get; }
        IBcmCmpImpcatedVendorsByEventRepository BcmCmpImpcatedVendorsByEventRepository { get; }

        IBcmCmpCrisesEventTeamRepository BcmCmpCrisesEventTeamRepository { get; }

        IBcmCmpPlanTeamRepository BcmCmpPlanTeamRepository { get; }

        IBcmCmpDamageAssetAssessmentRepository BcmCmpDamageAssetAssessmentRepository { get; }

        IBcmCmpCommandCenterRepository BcmCmpCommandCenterRepository { get; }

        IBcmCmpCommandCenterPlandRepository BcmCmpCommandCenterPlandRepository { get; }

        IBcmCmpCommunicationChannelRepository BcmCmpCommunicationChannelRepository { get; }
        IBcmCmpRelatedComuncationPlanRepository BcmCmpRelatedComuncationPlanRepository { get; }
        IBcmCmpQualitativeAssessmentCheckListRepository BcmCmpQualitativeAssessmentCheckListRepository { get; }

        IBcmCmpQualitativeAssessmentCheckListItemRepository BcmCmpQualitativeAssessmentCheckListItemRepository { get; }
        IBcmCmpExternalVendorCommuncationRepository BcmCmpExternalVendorCommuncationRepository { get; }
        IBcmCmpCrisesImproveRecomendationRepository BcmCmpCrisesImproveRecomendationRepository { get; }
        IBcmCmpSetupCommandCenterRepository BcmCmpSetupCommandCenterRepository { get; }

        IBcmCmpTestsExerciseRepository BcmCmpTestsExerciseRepository { get; }
        IBcmCmpCriseTypeRepository BcmCmpCriseTypeRepository { get; }
        IBcmCmpImpcatedApplicationRepository BcmCmpImpcatedApplicationRepository { get; }
        IBcmCmpDamagedAssetsDetailRepository BcmCmpDamagedAssetsDetailRepository { get; }
        IBcmCmpCrisisEventManagementPlanRepository BcmCmpCrisisEventManagementPlanRepository { get; }

        IBcmCmpTargetAudianceTypeRepository BcmCmpTargetAudianceTypeRepository { get; }
		

        IBcmCmpWarningandCommunicatioPlanRepository BcmCmpWarningandCommunicatioPlanRepository { get; }
        IBcmCmpOtherRequiredPlansActivatedPlanRepository BcmCmpOtherRequiredPlansActivatedPlanRepository { get; }
        IBcmCmpCommunicationChannelsTargetAudianceTypeRepository BcmCmpCommunicationChannelsTargetAudianceTypeRepository { get; }
		IBcmCmpRelatedCrisesResponsePlanRepository BcmCmpRelatedCrisesResponsePlanRepository { get; }

        IUnitOfWork UnitOfWork { get; }

    }
}
