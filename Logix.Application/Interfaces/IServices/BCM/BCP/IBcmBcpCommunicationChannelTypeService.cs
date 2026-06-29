using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpCommunicationChannelTypeService : IGenericQueryService<BcmBcpCommunicationChannelTypeDto, BcmBcpCommunicationChannelType>, IGenericWriteService<BcmBcpCommunicationChannelTypeAddDto, BcmBcpCommunicationChannelTypeEditDto> //BcpCommunicationChannelType 
    {
    }

}
