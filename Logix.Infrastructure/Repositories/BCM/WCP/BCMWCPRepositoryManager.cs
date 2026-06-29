using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IRepositories.BCM.WCP;

namespace Logix.Infrastructure.Repositories.BCM.WCP
{
    public class BCMWCPRepositoryManager : IBCMWCPRepositoryManager
    {

        private readonly IBcmWcpCommMapsFactRepository bcmWcpCommMapsFactRepository;
        private readonly IBcmWcpCommMapsSubFactRepository bcmWcpCommMapsSubFactRepository;

        private readonly IBcmWcpCommunicationEntityRepository bcmWcpCommEntityRepository;
        private readonly IBcmWcpCommunicationStructureRepository bcmWcpCommunicationStructureRepository;
        private readonly IBcmWcpExternalCommunicationRepository bcmWcpExtCommRepository;
        private readonly IBcmWcpInformationTypeRepository bcmWcpInfoTypeRepository;

        private readonly IBcmWcpRecordsDocRepository bcmWcpRecordsDocRepository;
        private readonly IBcmWcpRelatedPlanRepository bcmWcpRelatedPlanRepository;
        private readonly IBcmWcpCommunicationMapRepository bcmWcpCommMapRepository;

        private readonly IBcmWcpWcplanRepository bcmWcpWcplanRepository;
        private readonly IBcmSocialMediaRepository bcmWcpSocialMediaRepository;
        private readonly IBcmWcpMediaCommunicationDuringCrisesRepository bcmWcpMediaCommDuringCrRepository;
        private readonly IBcmWcpEmployeeCommunicationDuringCrisesRepository bcmWcpEmpCommDuringCrRepository;
        private readonly IBcmMediaAgencyRepository bcmWcpMediaAgenRepository;
        private readonly IBcmWcpSocialMediaCommunicationDuringCrisesRepository bcmWcpSocialMediaCommDuringCrRepository;
        private readonly IBcmWcpRelatedDocuementRepository bcmWcpRelatedDocRepository;
        private readonly IBcmWcpMediaPressReleaseTypeRepository bcmWcpMediaPressRepository;
        private readonly IBcmWcpExternalStakeholdersCommDuringCrisesRepository bcmWcpExternalStackHolderDuringCrRepository;
        private readonly IBcmWcpExternalStakeholdersCommAfterCrisesRepository bcmWcpExternalStakeholderAfterCrRepository;
        private readonly IBcmTargetAudianceTypeRepository bcmWcpTargetAudTypeRepository;
        private readonly IBcmModeOfCommunicationRepository bcmWcpModeOfCommRepository;

        private readonly IUnitOfWork unitOfWork;

        public BCMWCPRepositoryManager(

            IBcmWcpCommMapsFactRepository bcmWcpCommMapsFactRepository,
            IBcmWcpCommMapsSubFactRepository bcmWcpCommMapsSubFactRepository,

            IBcmWcpCommunicationEntityRepository bcmWcpCommEntityRepository,
            IBcmWcpCommunicationStructureRepository bcmWcpCommunicationStructureRepository,
            IBcmWcpExternalCommunicationRepository bcmWcpExtCommRepository,
            IBcmWcpInformationTypeRepository bcmWcpInfoTypeRepository,

            IBcmWcpRecordsDocRepository bcmWcpRecordsDocRepository,
            IBcmWcpRelatedPlanRepository bcmWcpRelatedPlanRepository,
            IBcmWcpCommunicationMapRepository bcmWcpCommMapRepository,
            IBcmWcpWcplanRepository bcmWcpWcplanRepository,
            IBcmModeOfCommunicationRepository bcmWcpModeOfCommRepository,
            IBcmTargetAudianceTypeRepository bcmWcpTargetAudTypeRepository,
            IBcmWcpExternalStakeholdersCommAfterCrisesRepository bcmWcpExternalStakeholderAfterCrRepository,
            IBcmWcpExternalStakeholdersCommDuringCrisesRepository bcmWcpExternalStackHolderDuringCrRepository,
            IBcmWcpMediaPressReleaseTypeRepository bcmWcpMediaPressRepository,
            IBcmWcpRelatedDocuementRepository bcmWcpRelatedDocRepository,
            IBcmWcpSocialMediaCommunicationDuringCrisesRepository bcmWcpSocialMediaCommDuringCrRepository,
            IBcmMediaAgencyRepository bcmWcpMediaAgenRepository,
            IBcmWcpEmployeeCommunicationDuringCrisesRepository bcmWcpEmpCommDuringCrRepository,
            IBcmWcpMediaCommunicationDuringCrisesRepository bcmWcpMediaCommDuringCrRepository,
            IBcmSocialMediaRepository bcmWcpSocialMediaRepository,

            IUnitOfWork unitOfWork)
        {
            this.bcmWcpCommMapsFactRepository = bcmWcpCommMapsFactRepository;
            this.bcmWcpCommMapsSubFactRepository = bcmWcpCommMapsSubFactRepository;

            this.bcmWcpCommEntityRepository = bcmWcpCommEntityRepository;
            this.bcmWcpCommunicationStructureRepository = bcmWcpCommunicationStructureRepository;
            this.bcmWcpExtCommRepository = bcmWcpExtCommRepository;
            this.bcmWcpInfoTypeRepository = bcmWcpInfoTypeRepository;

            this.bcmWcpRecordsDocRepository = bcmWcpRecordsDocRepository;
            this.bcmWcpRelatedPlanRepository = bcmWcpRelatedPlanRepository;
            this.bcmWcpCommMapRepository = bcmWcpCommMapRepository;

            this.bcmWcpWcplanRepository = bcmWcpWcplanRepository;
            this.bcmWcpModeOfCommRepository = bcmWcpModeOfCommRepository;
            this.bcmWcpTargetAudTypeRepository = bcmWcpTargetAudTypeRepository;
            this.bcmWcpExternalStakeholderAfterCrRepository = bcmWcpExternalStakeholderAfterCrRepository;
            this.bcmWcpExternalStackHolderDuringCrRepository = bcmWcpExternalStackHolderDuringCrRepository;
            this.bcmWcpMediaPressRepository = bcmWcpMediaPressRepository;
            this.bcmWcpRelatedDocRepository = bcmWcpRelatedDocRepository;
            this.bcmWcpSocialMediaCommDuringCrRepository = bcmWcpSocialMediaCommDuringCrRepository;
            this.bcmWcpMediaAgenRepository = bcmWcpMediaAgenRepository;
            this.bcmWcpEmpCommDuringCrRepository = bcmWcpEmpCommDuringCrRepository;
            this.bcmWcpMediaCommDuringCrRepository = bcmWcpMediaCommDuringCrRepository;
            this.bcmWcpSocialMediaRepository = bcmWcpSocialMediaRepository;
            this.unitOfWork = unitOfWork;

        }

        public IBcmWcpCommMapsFactRepository BcmWcpCommMapsFactRepository => bcmWcpCommMapsFactRepository;

        public IBcmWcpCommMapsSubFactRepository BcmWcpCommMapsSubFactRepository => bcmWcpCommMapsSubFactRepository;



        public IBcmWcpCommunicationEntityRepository BcmWcpCommunicationEntityRepository => bcmWcpCommEntityRepository;
        public IBcmWcpCommunicationStructureRepository BcmWcpCommunicationStructureRepository => bcmWcpCommunicationStructureRepository;

        public IBcmWcpExternalCommunicationRepository BcmWcpExternalCommunicationRepository => bcmWcpExtCommRepository;
        public IBcmWcpInformationTypeRepository BcmWcpInformationTypeRepository => bcmWcpInfoTypeRepository;
        public IBcmWcpRecordsDocRepository BcmWcpRecordsDocRepository => bcmWcpRecordsDocRepository;
        public IBcmWcpRelatedPlanRepository BcmWcpRelatedPlanRepository => bcmWcpRelatedPlanRepository;
        public IBcmWcpCommunicationMapRepository BcmWcpCommunicationMapRepository => bcmWcpCommMapRepository;
        public IBcmWcpWcplanRepository BcmWcpWcplanRepository => bcmWcpWcplanRepository;
        public IBcmModeOfCommunicationRepository BcmModeOfCommunicationRepository => bcmWcpModeOfCommRepository;
        public IBcmTargetAudianceTypeRepository BcmTargetAudianceTypeRepository => bcmWcpTargetAudTypeRepository;
        public IBcmWcpExternalStakeholdersCommAfterCrisesRepository BcmWcpExternalStakeholdersCommAfterCrisesRepository => bcmWcpExternalStakeholderAfterCrRepository;
        public IBcmWcpExternalStakeholdersCommDuringCrisesRepository BcmWcpExternalStakeholdersCommDuringCrisesRepository => bcmWcpExternalStackHolderDuringCrRepository;
        public IBcmWcpMediaPressReleaseTypeRepository BcmWcpMediaPressReleaseTypeRepository => bcmWcpMediaPressRepository;
        public IBcmWcpRelatedDocuementRepository BcmWcpRelatedDocuementRepository => bcmWcpRelatedDocRepository;
        public IBcmWcpSocialMediaCommunicationDuringCrisesRepository BcmWcpSocialMediaCommunicationDuringCrisesRepository => bcmWcpSocialMediaCommDuringCrRepository;
        public IBcmMediaAgencyRepository BcmMediaAgencyRepository => bcmWcpMediaAgenRepository;
        public IBcmWcpEmployeeCommunicationDuringCrisesRepository BcmWcpEmployeeCommunicationDuringCrisesRepository => bcmWcpEmpCommDuringCrRepository;
        public IBcmWcpMediaCommunicationDuringCrisesRepository BcmWcpMediaCommunicationDuringCrisesRepository => bcmWcpMediaCommDuringCrRepository;
        public IBcmSocialMediaRepository BcmSocialMediaRepository => bcmWcpSocialMediaRepository;

        public IUnitOfWork UnitOfWork => unitOfWork;

    }

}
