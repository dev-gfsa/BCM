using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpCommunicationChannelsModeService : IGenericQueryService<BcmBcpCommunicationChannelsModeDto, BcmBcpCommunicationChannelsModesVw>, IGenericWriteService<BcmBcpCommunicationChannelsModeDto, BcmBcpCommunicationChannelsModeEditDto> //BcmBcpCommunicationChannelsMode 
    {
    }

}
