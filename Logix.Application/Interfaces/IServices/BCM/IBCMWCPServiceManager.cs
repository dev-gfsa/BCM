using Logix.Application.Interfaces.IServices.BCM.WCP;

namespace Logix.Application.Interfaces.IServices.BCM
{
    public interface IBCMWCPServiceManager
    {

        IBcmWcpCommMapsFactService BcmWcpCommMapsFactService { get; }
        IBcmWcpCommMapsSubFactService BcmWcpCommMapsSubFactService { get; }
        IBcmWcpCommunicationEntityService BcmWcpCommunicationEntityService { get; }
        IBcmWcpCommunicationMapService BcmWcpCommunicationMapService { get; }
        IBcmWcpCommunicationStructureService BcmWcpCommunicationStructureService { get; }
        IBcmWcpExternalCommunicationService BcmWcpExternalCommunicationService { get; }
        IBcmWcpInformationTypeService BcmWcpInformationTypeService { get; }
        IBcmWcpRecordsDocService BcmWcpRecordsDocService { get; }
        IBcmWcpRelatedPlanService BcmWcpRelatedPlanService { get; }
        IBcmWcpWcplanService BcmWcpWcplanService { get; }
        IBcmMediaAgencyService BcmMediaAgencyService { get; }
        IBcmModeOfCommunicationService BcmModeOfCommunicationService { get; }
        IBcmSocialMediaService BcmSocialMediaService { get; }
        IBcmTargetAudianceTypeService BcmTargetAudianceTypeService { get; }
        IBcmWcpEmployeeCommunicationDuringCrisesService BcmWcpEmployeeCommunicationDuringCrisesService { get; }
        IBcmWcpSocialMediaCommunicationDuringCrisesService BcmWcpSocialMediaCommunicationDuringCrisesService { get; }
        IBcmWcpExternalStakeholdersCommDuringCrisesService BcmWcpExternalStakeholdersCommDuringCrisesService { get; }
        IBcmWcpExternalStakeholdersCommAfterCrisesService BcmWcpExternalStakeholdersCommAfterCrisesService { get; }
        IBcmWcpRelatedDocuementService BcmWcpRelatedDocuementService { get; }
        IBcmWcpMediaPressReleaseTypeService BcmWcpMediaPressReleaseTypeService { get; }
        IBcmWcpMediaCommunicationDuringCrisesService BcmWcpMediaCommunicationDuringCrisesService { get; }




    }
}

