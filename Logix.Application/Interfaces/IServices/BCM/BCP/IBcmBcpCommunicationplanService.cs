using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpCommunicationplanService : IGenericQueryService<BcmBcpCommunicationplanDto, BcmBcpCommunicationplan>, IGenericWriteService<BcmBcpCommunicationplanDto, BcmBcpCommunicationplanEditDto> //BcmBcpCommunicationplan 
    {
    }

}
