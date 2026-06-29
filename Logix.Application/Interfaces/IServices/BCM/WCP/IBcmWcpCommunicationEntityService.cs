using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Application.Interfaces.IServices.BCM.WCP

{
    public interface IBcmWcpCommunicationEntityService : IGenericQueryService<BcmWcpCommunicationEntityDto, BcmWcpCommunicationEntityVw>, IGenericWriteService<BcmWcpCommunicationEntityDto, BcmWcpCommunicationEntityEditDto> //BcmWcpCommunicationEntity 
    {


    }

}
