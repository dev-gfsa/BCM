using Logix.Application.Interfaces.IServices.BCM;
using Logix.Application.Interfaces.IServices.BCM.WCP;

namespace Logix.Application.Services.BCM
{
    public class BCMWCPServiceManager : IBCMWCPServiceManager
    {
        private readonly IBcmWcpCommMapsFactService bcmWcpCommMapsFactService;
        private readonly IBcmWcpCommMapsSubFactService bcmWcpCommMapsSubFactService;
        private readonly IBcmWcpCommunicationEntityService bcmWcpCommEntityService;
        private readonly IBcmWcpCommunicationStructureService bcmWcpCommunicationStructureService;
        private readonly IBcmWcpExternalCommunicationService bcmWcpExtCommService;
        private readonly IBcmWcpInformationTypeService bcmWcpInfoTypeService;
        private readonly IBcmWcpRecordsDocService bcmWcpRecordsDocService;
        private readonly IBcmWcpRelatedPlanService bcmWcpRelatedPlanService;
        private readonly IBcmWcpCommunicationMapService bcmWcpCommMapService;
        private readonly IBcmSocialMediaService bcmWcpSocialMediaService;
        private readonly IBcmWcpMediaCommunicationDuringCrisesService bcmWcpMediaCommDuringCrService;
        private readonly IBcmWcpEmployeeCommunicationDuringCrisesService bcmWcpEmpCommDuringCrService;
        private readonly IBcmMediaAgencyService bcmWcpMediaAgenService;
        private readonly IBcmWcpSocialMediaCommunicationDuringCrisesService bcmWcpSocialMediaCommDuringCrService;
        private readonly IBcmWcpRelatedDocuementService bcmWcpRelatedDocService;
        private readonly IBcmWcpMediaPressReleaseTypeService bcmWcpMediaPressTypeService;
        private readonly IBcmWcpExternalStakeholdersCommDuringCrisesService bcmWcpExternalStackholderDurindCrService;
        private readonly IBcmWcpExternalStakeholdersCommAfterCrisesService bcmWcpExternalStackholderAfterCrService;
        private readonly IBcmTargetAudianceTypeService bcmWcpTragetAudTypeService;
        private readonly IBcmModeOfCommunicationService bcmWcpModeOfCommService;

        private readonly IBcmWcpWcplanService bcmWcpWcplanService;


        public BCMWCPServiceManager(
             IBcmWcpCommMapsFactService bcmWcpCommMapsFactService,
             IBcmWcpCommMapsSubFactService bcmWcpCommMapsSubFactService,

             IBcmWcpCommunicationEntityService bcmWcpCommEntityService,
             IBcmWcpCommunicationStructureService bcmWcpCommunicationStructureService,
             IBcmWcpExternalCommunicationService bcmWcpExtCommService,
             IBcmWcpInformationTypeService bcmWcpInfoTypeService,

             IBcmWcpRecordsDocService bcmWcpRecordsDocService,
             IBcmWcpRelatedPlanService bcmWcpRelatedPlanService,
             IBcmWcpCommunicationMapService bcmWcpCommMapService,
             IBcmModeOfCommunicationService bcmWcpModeOfCommService,
             IBcmTargetAudianceTypeService bcmWcpTragetAudTypeService,
             IBcmWcpExternalStakeholdersCommAfterCrisesService bcmWcpExternalStackholderAfterCrService,
             IBcmWcpExternalStakeholdersCommDuringCrisesService bcmWcpExternalStackholderDurindCrService,
             IBcmWcpMediaPressReleaseTypeService bcmWcpMediaPressTypeService,
             IBcmWcpRelatedDocuementService bcmWcpRelatedDocService,
             IBcmWcpSocialMediaCommunicationDuringCrisesService bcmWcpSocialMediaCommDuringCrService,
             IBcmMediaAgencyService bcmWcpMediaAgenService,
             IBcmWcpEmployeeCommunicationDuringCrisesService bcmWcpEmpCommDuringCrService,
             IBcmWcpMediaCommunicationDuringCrisesService bcmWcpMediaCommDuringCrService,
             IBcmSocialMediaService bcmWcpSocialMediaService,


             IBcmWcpWcplanService bcmWcpWcplanService
            )

        {
            this.bcmWcpCommMapsFactService = bcmWcpCommMapsFactService;
            this.bcmWcpCommMapsSubFactService = bcmWcpCommMapsSubFactService;
            this.bcmWcpCommEntityService = bcmWcpCommEntityService;
            this.bcmWcpCommunicationStructureService = bcmWcpCommunicationStructureService;
            this.bcmWcpExtCommService = bcmWcpExtCommService;
            this.bcmWcpInfoTypeService = bcmWcpInfoTypeService;
            this.bcmWcpRecordsDocService = bcmWcpRecordsDocService;
            this.bcmWcpRelatedPlanService = bcmWcpRelatedPlanService;
            this.bcmWcpCommMapService = bcmWcpCommMapService;
            this.bcmWcpWcplanService = bcmWcpWcplanService;
            this.bcmWcpModeOfCommService = bcmWcpModeOfCommService;
            this.bcmWcpTragetAudTypeService = bcmWcpTragetAudTypeService;
            this.bcmWcpExternalStackholderAfterCrService = bcmWcpExternalStackholderAfterCrService;
            this.bcmWcpExternalStackholderDurindCrService = bcmWcpExternalStackholderDurindCrService;
            this.bcmWcpMediaPressTypeService = bcmWcpMediaPressTypeService;
            this.bcmWcpRelatedDocService = bcmWcpRelatedDocService;
            this.bcmWcpSocialMediaCommDuringCrService = bcmWcpSocialMediaCommDuringCrService;
            this.bcmWcpMediaAgenService = bcmWcpMediaAgenService;
            this.bcmWcpEmpCommDuringCrService = bcmWcpEmpCommDuringCrService;
            this.bcmWcpMediaCommDuringCrService = bcmWcpMediaCommDuringCrService;
            this.bcmWcpSocialMediaService = bcmWcpSocialMediaService;
        }

        public IBcmWcpCommMapsFactService BcmWcpCommMapsFactService => bcmWcpCommMapsFactService;
        public IBcmWcpCommMapsSubFactService BcmWcpCommMapsSubFactService => bcmWcpCommMapsSubFactService;
        public IBcmWcpCommunicationEntityService BcmWcpCommunicationEntityService => bcmWcpCommEntityService;
        public IBcmWcpCommunicationStructureService BcmWcpCommunicationStructureService => bcmWcpCommunicationStructureService;

        public IBcmWcpExternalCommunicationService BcmWcpExternalCommunicationService => bcmWcpExtCommService;

        public IBcmWcpInformationTypeService BcmWcpInformationTypeService => bcmWcpInfoTypeService;

        public IBcmWcpRecordsDocService BcmWcpRecordsDocService => bcmWcpRecordsDocService;
        public IBcmWcpRelatedPlanService BcmWcpRelatedPlanService => bcmWcpRelatedPlanService;
        public IBcmWcpCommunicationMapService BcmWcpCommunicationMapService => bcmWcpCommMapService;
        public IBcmWcpWcplanService BcmWcpWcplanService => bcmWcpWcplanService;
        public IBcmModeOfCommunicationService BcmModeOfCommunicationService => bcmWcpModeOfCommService;
        public IBcmTargetAudianceTypeService BcmTargetAudianceTypeService => bcmWcpTragetAudTypeService;
        public IBcmWcpExternalStakeholdersCommAfterCrisesService BcmWcpExternalStakeholdersCommAfterCrisesService => bcmWcpExternalStackholderAfterCrService;
        public IBcmWcpExternalStakeholdersCommDuringCrisesService BcmWcpExternalStakeholdersCommDuringCrisesService => bcmWcpExternalStackholderDurindCrService;
        public IBcmWcpMediaPressReleaseTypeService BcmWcpMediaPressReleaseTypeService => bcmWcpMediaPressTypeService;
        public IBcmWcpRelatedDocuementService BcmWcpRelatedDocuementService => bcmWcpRelatedDocService;
        public IBcmWcpSocialMediaCommunicationDuringCrisesService BcmWcpSocialMediaCommunicationDuringCrisesService => bcmWcpSocialMediaCommDuringCrService;
        public IBcmMediaAgencyService BcmMediaAgencyService => bcmWcpMediaAgenService;
        public IBcmWcpEmployeeCommunicationDuringCrisesService BcmWcpEmployeeCommunicationDuringCrisesService => bcmWcpEmpCommDuringCrService;
        public IBcmWcpMediaCommunicationDuringCrisesService BcmWcpMediaCommunicationDuringCrisesService => bcmWcpMediaCommDuringCrService;
        public IBcmSocialMediaService BcmSocialMediaService => bcmWcpSocialMediaService;



    }
}
