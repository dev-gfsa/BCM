using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpPlanCommunicationChannelService : IGenericQueryService<BcmBcpPlanCommunicationChannelDto, BcmBcpPlanCommunicationChannel>, IGenericWriteService<BcmBcpPlanCommunicationChannelAddDto, BcmBcpPlanCommunicationChannelEditDto> //BcpPlanCommunicationChannel 
    {
    }

}
