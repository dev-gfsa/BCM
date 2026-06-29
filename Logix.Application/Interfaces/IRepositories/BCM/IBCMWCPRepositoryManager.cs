using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories.BCM.WCP;

namespace Logix.Application.Interfaces.IRepositories.BCM
{
    public interface IBCMWCPRepositoryManager // WCP
    {

        IBcmWcpCommMapsFactRepository BcmWcpCommMapsFactRepository { get; }
        IBcmWcpCommMapsSubFactRepository BcmWcpCommMapsSubFactRepository { get; }
        IBcmWcpCommunicationEntityRepository BcmWcpCommunicationEntityRepository { get; }
        IBcmWcpCommunicationStructureRepository BcmWcpCommunicationStructureRepository { get; }
        IBcmWcpExternalCommunicationRepository BcmWcpExternalCommunicationRepository { get; }
        IBcmWcpInformationTypeRepository BcmWcpInformationTypeRepository { get; }
        IBcmWcpCommunicationMapRepository BcmWcpCommunicationMapRepository { get; }
        IBcmWcpRecordsDocRepository BcmWcpRecordsDocRepository { get; }
        IBcmWcpRelatedPlanRepository BcmWcpRelatedPlanRepository { get; }
        IBcmMediaAgencyRepository BcmMediaAgencyRepository { get; }
        IBcmModeOfCommunicationRepository BcmModeOfCommunicationRepository { get; }
        IBcmSocialMediaRepository BcmSocialMediaRepository { get; }
        IBcmTargetAudianceTypeRepository BcmTargetAudianceTypeRepository { get; }
        IBcmWcpWcplanRepository BcmWcpWcplanRepository { get; }
        IBcmWcpEmployeeCommunicationDuringCrisesRepository BcmWcpEmployeeCommunicationDuringCrisesRepository { get; }
        IBcmWcpExternalStakeholdersCommAfterCrisesRepository BcmWcpExternalStakeholdersCommAfterCrisesRepository { get; }
        IBcmWcpExternalStakeholdersCommDuringCrisesRepository BcmWcpExternalStakeholdersCommDuringCrisesRepository { get; }
        IBcmWcpMediaCommunicationDuringCrisesRepository BcmWcpMediaCommunicationDuringCrisesRepository { get; }
        IBcmWcpMediaPressReleaseTypeRepository BcmWcpMediaPressReleaseTypeRepository { get; }
        IBcmWcpRelatedDocuementRepository BcmWcpRelatedDocuementRepository { get; }
        IBcmWcpSocialMediaCommunicationDuringCrisesRepository BcmWcpSocialMediaCommunicationDuringCrisesRepository { get; }

        IUnitOfWork UnitOfWork { get; }
    }
}
