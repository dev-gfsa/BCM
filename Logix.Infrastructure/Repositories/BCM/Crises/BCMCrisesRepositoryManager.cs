using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IRepositories.BCM.Crises;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BCMCrisesRepositoryManager : IBCMCrisesRepositoryManager
    {

        private readonly IBcmCmpAssetTypeRepository _bcmAssetTypeRepository;
        private readonly IBcmCmpRelatedCrisesResponsePlanRepository _bcmCmpRelatedCrisesResponsePlanRepository;


        private readonly IBcmCmpCriseEventRepository _cmpCriseEventRepository;
        private readonly IBcmCmpCasueRepository _bcmCmpCasueRepository;
        private readonly IBcmCmpImpcatedLocationsByEventRepository _bcmCmpImpcatedLocationsByEventRepository;
        private readonly IBcmCmpImpcatedProcessesByEventRepository _bcmCmpImpcatedProcessesByEventRepository;
        private readonly IBcmCmpCrisisManagementPlanRepository _bcmCmpCrisisManagementPlanRepository;


        private readonly IBcmCmpImpcatedEmpByEventRepository _bcmCmpImpcatedEmpByEventRepository;
        private readonly IBcmCmpCrisesEventTeamRepository _bcmCmpCrisesEventTeamRepository;
        private readonly IBcmCmpImpcatedVendorsByEventRepository _bcmCmpImpcatedVendorsByEventRepository;
        private readonly IBcmCmpPlanTeamRepository _bcmCmpPlanTeameRepository;
        private readonly IBcmCmpDamageAssetAssessmentRepository _bcmCmpDamageAssetAssessmentRepository;
        private readonly IBcmCmpCommandCenterRepository _bcmCmpCommandCenterRepository;
        private readonly IBcmCmpCommandCenterPlandRepository _bcmCmpCommandCenterPlandRepository;
        private readonly IBcmCmpCommunicationChannelRepository _bcmCmpCommunicationChannelRepository;
        private readonly IBcmCmpRelatedComuncationPlanRepository _bcmCmpRelatedComuncationPlanRepository;
        private readonly IBcmCmpQualitativeAssessmentCheckListRepository _bcmCmpQualitativeAssessmentCheckListRepository;
        private readonly IBcmCmpQualitativeAssessmentCheckListItemRepository _bcmCmpQualitativeAssessmentCheckListItemRepository;
        private readonly IBcmCmpExternalVendorCommuncationRepository _bcmCmpExternalVendorCommuncationRepository;
        private readonly IBcmCmpCrisesImproveRecomendationRepository _bcmCmpCrisesImproveRecomendationRepository;

        private readonly IBcmCmpSetupCommandCenterRepository _bcmCmpSetupCommandCenterRepository;
        private readonly IBcmCmpTestsExerciseRepository _bcmCmpTestsExerciseRepository;
        private readonly IBcmCmpCriseTypeRepository _bcmCmpCriseTypeRepository;
        private readonly IBcmCmpImpcatedApplicationRepository _bcmCmpImpcatedApplicationRepository;
        private readonly IBcmCmpDamagedAssetsDetailRepository _bcmCmpDamagedAssetsDetailRepository;
        private readonly IBcmCmpCrisisEventManagementPlanRepository _bcmCmpCrisisEventManagementPlanRepository;
        private readonly IBcmCmpTargetAudianceTypeRepository _bcmCmpTargetAudianceTypeRepository;
        private readonly IBcmCmpWarningandCommunicatioPlanRepository _bcmCmpWarningandCommunicatioPlanRepository;
        private readonly IBcmCmpOtherRequiredPlansActivatedPlanRepository _bcmCmpOtherRequiredPlansActivatedPlanRepository;
        private readonly IBcmCmpCommunicationChannelsTargetAudianceTypeRepository _bcmCmpCommunicationChannelsTargetAudianceTypeRepository;

        private readonly IUnitOfWork _unitOfWork;
        public BCMCrisesRepositoryManager(IUnitOfWork unitOfWork, IBcmCmpCriseEventRepository bcmCmpCriseEventRepository

            , IBcmCmpAssetTypeRepository bcmCmpAssetTypeRepository
            , IBcmCmpRelatedCrisesResponsePlanRepository _bcmCmpRelatedCrisesResponsePlanRepository


			 , IBcmCmpCasueRepository bcmCmpCasueRepository
            , IBcmCmpImpcatedLocationsByEventRepository bcmCmpImpcatedLocationsByEventRepository
            , IBcmCmpImpcatedProcessesByEventRepository bcmCmpImpcatedProcessesByEventRepository
            , IBcmCmpImpcatedEmpByEventRepository bcmCmpImpcatedEmpByEventRepository
            , IBcmCmpCrisisManagementPlanRepository bcmCmpCrisisManagementPlanRepository
            , IBcmCmpImpcatedVendorsByEventRepository bcmCmpImpcatedVendorsByEventRepository
            , IBcmCmpCrisesEventTeamRepository bcmCmpCrisesEventTeamRepository
            , IBcmCmpPlanTeamRepository bcmCmpPlanTeamRepository
            , IBcmCmpDamageAssetAssessmentRepository bcmCmpDamageAssetAssessmentRepository
            , IBcmCmpCommandCenterRepository bcmCmpCommandCenterRepository
            , IBcmCmpCommandCenterPlandRepository bcmCmpCommandCenterPlandRepository
            , IBcmCmpCommunicationChannelRepository bcmCmpCommunicationChannelRepository
            , IBcmCmpRelatedComuncationPlanRepository bcmCmpRelatedComuncationPlanRepository
            , IBcmCmpQualitativeAssessmentCheckListRepository bcmCmpQualitativeAssessmentCheckListRepository
            , IBcmCmpExternalVendorCommuncationRepository bcmCmpExternalVendorCommuncationRepository
            , IBcmCmpCrisesImproveRecomendationRepository bcmCmpCrisesImproveRecomendationRepository
            , IBcmCmpSetupCommandCenterRepository bcmCmpSetupCommandCenterRepository
            , IBcmCmpTestsExerciseRepository bcmCmpTestsExerciseRepository,
            IBcmCmpCriseTypeRepository bcmCmpCriseTypeRepository,
            IBcmCmpImpcatedApplicationRepository bcmCmpImpcatedApplicationRepository,
            IBcmCmpDamagedAssetsDetailRepository bcmCmpDamagedAssetsDetailRepository,
            IBcmCmpCrisisEventManagementPlanRepository bcmCmpCrisisEventManagementPlanRepository,
            IBcmCmpTargetAudianceTypeRepository bcmCmpTargetAudianceTypeRepository,
            IBcmCmpWarningandCommunicatioPlanRepository bcmCmpWarningandCommunicatioPlanRepository,
            IBcmCmpOtherRequiredPlansActivatedPlanRepository bcmCmpOtherRequiredPlansActivatedPlanRepository,
            IBcmCmpQualitativeAssessmentCheckListItemRepository bcmCmpQualitativeAssessmentCheckListItemRepository,
            IBcmCmpCommunicationChannelsTargetAudianceTypeRepository bcmCmpCommunicationChannelsTargetAudianceTypeRepository)
        {
            this._unitOfWork = unitOfWork;

            this._bcmAssetTypeRepository = bcmCmpAssetTypeRepository;
            this._bcmCmpRelatedCrisesResponsePlanRepository = _bcmCmpRelatedCrisesResponsePlanRepository;


            this._cmpCriseEventRepository = bcmCmpCriseEventRepository;
            this._bcmCmpCasueRepository = bcmCmpCasueRepository;
            this._bcmCmpImpcatedLocationsByEventRepository = bcmCmpImpcatedLocationsByEventRepository;
            this._bcmCmpImpcatedProcessesByEventRepository = bcmCmpImpcatedProcessesByEventRepository;
            this._bcmCmpImpcatedEmpByEventRepository = bcmCmpImpcatedEmpByEventRepository;
            this._bcmCmpCrisisManagementPlanRepository = bcmCmpCrisisManagementPlanRepository;
            this._bcmCmpImpcatedVendorsByEventRepository = bcmCmpImpcatedVendorsByEventRepository;
            this._bcmCmpCrisesEventTeamRepository = bcmCmpCrisesEventTeamRepository;
            this._bcmCmpPlanTeameRepository = bcmCmpPlanTeamRepository;
            this._bcmCmpDamageAssetAssessmentRepository = bcmCmpDamageAssetAssessmentRepository;
            this._bcmCmpCommandCenterRepository = bcmCmpCommandCenterRepository;
            this._bcmCmpCommandCenterPlandRepository = bcmCmpCommandCenterPlandRepository;
            this._bcmCmpCommunicationChannelRepository = bcmCmpCommunicationChannelRepository;
            this._bcmCmpRelatedComuncationPlanRepository = bcmCmpRelatedComuncationPlanRepository;
            this._bcmCmpQualitativeAssessmentCheckListRepository = bcmCmpQualitativeAssessmentCheckListRepository;
            this._bcmCmpQualitativeAssessmentCheckListItemRepository = bcmCmpQualitativeAssessmentCheckListItemRepository;
            this._bcmCmpExternalVendorCommuncationRepository = bcmCmpExternalVendorCommuncationRepository;
            this._bcmCmpCrisesImproveRecomendationRepository = bcmCmpCrisesImproveRecomendationRepository;
            this._bcmCmpSetupCommandCenterRepository = bcmCmpSetupCommandCenterRepository;
            this._bcmCmpTestsExerciseRepository = bcmCmpTestsExerciseRepository;
            this._bcmCmpCriseTypeRepository = bcmCmpCriseTypeRepository;
            this._bcmCmpImpcatedApplicationRepository = bcmCmpImpcatedApplicationRepository;
            this._bcmCmpDamagedAssetsDetailRepository = bcmCmpDamagedAssetsDetailRepository;
            this._bcmCmpCrisisEventManagementPlanRepository = bcmCmpCrisisEventManagementPlanRepository;
            this._bcmCmpTargetAudianceTypeRepository = bcmCmpTargetAudianceTypeRepository;
            this._bcmCmpWarningandCommunicatioPlanRepository = bcmCmpWarningandCommunicatioPlanRepository;
            this._bcmCmpOtherRequiredPlansActivatedPlanRepository = bcmCmpOtherRequiredPlansActivatedPlanRepository;
            this._bcmCmpCommunicationChannelsTargetAudianceTypeRepository = bcmCmpCommunicationChannelsTargetAudianceTypeRepository;

        }


        public IUnitOfWork UnitOfWork => _unitOfWork;

        public IBcmCmpAssetTypeRepository BcmCmpAssetTypeRepository => _bcmAssetTypeRepository;
        public IBcmCmpRelatedCrisesResponsePlanRepository BcmCmpRelatedCrisesResponsePlanRepository => _bcmCmpRelatedCrisesResponsePlanRepository;





        public IBcmCmpCriseEventRepository BcmCmpCriseEventRepository => _cmpCriseEventRepository;

        public IBcmCmpCasueRepository BcmCmpCasueRepository => _bcmCmpCasueRepository;

        public IBcmCmpImpcatedLocationsByEventRepository BcmCmpImpcatedLocationsByEventRepository => _bcmCmpImpcatedLocationsByEventRepository;

        public IBcmCmpImpcatedProcessesByEventRepository BcmCmpImpcatedProcessesByEventRepository => _bcmCmpImpcatedProcessesByEventRepository;

        public IBcmCmpImpcatedEmpByEventRepository BcmCmpImpcatedEmpByEventRepository => _bcmCmpImpcatedEmpByEventRepository;



        public IBcmCmpCrisisManagementPlanRepository BcmCmpCrisisManagementPlanRepository => _bcmCmpCrisisManagementPlanRepository;



        public IBcmCmpImpcatedVendorsByEventRepository BcmCmpImpcatedVendorsByEventRepository => _bcmCmpImpcatedVendorsByEventRepository;

        public IBcmCmpCrisesEventTeamRepository BcmCmpCrisesEventTeamRepository => _bcmCmpCrisesEventTeamRepository;

        public IBcmCmpPlanTeamRepository BcmCmpPlanTeamRepository => _bcmCmpPlanTeameRepository;

        public IBcmCmpDamageAssetAssessmentRepository BcmCmpDamageAssetAssessmentRepository => _bcmCmpDamageAssetAssessmentRepository;

        public IBcmCmpCommandCenterRepository BcmCmpCommandCenterRepository => _bcmCmpCommandCenterRepository;
        public IBcmCmpCommandCenterPlandRepository BcmCmpCommandCenterPlandRepository => _bcmCmpCommandCenterPlandRepository;

        public IBcmCmpCommunicationChannelRepository BcmCmpCommunicationChannelRepository => _bcmCmpCommunicationChannelRepository;

        public IBcmCmpRelatedComuncationPlanRepository BcmCmpRelatedComuncationPlanRepository => _bcmCmpRelatedComuncationPlanRepository;

        public IBcmCmpQualitativeAssessmentCheckListRepository BcmCmpQualitativeAssessmentCheckListRepository => _bcmCmpQualitativeAssessmentCheckListRepository;

        public IBcmCmpExternalVendorCommuncationRepository BcmCmpExternalVendorCommuncationRepository => _bcmCmpExternalVendorCommuncationRepository;

        public IBcmCmpCrisesImproveRecomendationRepository BcmCmpCrisesImproveRecomendationRepository => _bcmCmpCrisesImproveRecomendationRepository;

        public IBcmCmpSetupCommandCenterRepository BcmCmpSetupCommandCenterRepository => _bcmCmpSetupCommandCenterRepository;

        public IBcmCmpTestsExerciseRepository BcmCmpTestsExerciseRepository => _bcmCmpTestsExerciseRepository;

        public IBcmCmpCriseTypeRepository BcmCmpCriseTypeRepository => _bcmCmpCriseTypeRepository;

        public IBcmCmpImpcatedApplicationRepository BcmCmpImpcatedApplicationRepository => _bcmCmpImpcatedApplicationRepository;

        public IBcmCmpDamagedAssetsDetailRepository BcmCmpDamagedAssetsDetailRepository => _bcmCmpDamagedAssetsDetailRepository;

        public IBcmCmpCrisisEventManagementPlanRepository BcmCmpCrisisEventManagementPlanRepository => _bcmCmpCrisisEventManagementPlanRepository;

        public IBcmCmpTargetAudianceTypeRepository BcmCmpTargetAudianceTypeRepository => _bcmCmpTargetAudianceTypeRepository;

        public IBcmCmpWarningandCommunicatioPlanRepository BcmCmpWarningandCommunicatioPlanRepository => _bcmCmpWarningandCommunicatioPlanRepository;

        public IBcmCmpOtherRequiredPlansActivatedPlanRepository BcmCmpOtherRequiredPlansActivatedPlanRepository => _bcmCmpOtherRequiredPlansActivatedPlanRepository;

        public IBcmCmpQualitativeAssessmentCheckListItemRepository BcmCmpQualitativeAssessmentCheckListItemRepository => _bcmCmpQualitativeAssessmentCheckListItemRepository;

        public IBcmCmpCommunicationChannelsTargetAudianceTypeRepository BcmCmpCommunicationChannelsTargetAudianceTypeRepository => _bcmCmpCommunicationChannelsTargetAudianceTypeRepository;
    }
}
