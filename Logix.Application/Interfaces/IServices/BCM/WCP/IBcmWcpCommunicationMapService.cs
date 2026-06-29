using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Application.Interfaces.IServices.BCM.WCP

{
    public interface IBcmWcpCommunicationMapService : IGenericQueryService<BcmWcpCommunicationMapDto, BcmWcpCommunicationMapsVw>, IGenericWriteService<BcmWcpCommunicationMapDto, BcmWcpCommunicationMapEditDto> //BcmWcpCommunicationMap 
    {


    }

}
