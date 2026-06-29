using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Application.Interfaces.IServices.BCM.WCP


{
    public interface IBcmWcpCommunicationStructureService : IGenericQueryService<BcmWcpCommunicationStructureDto, BcmWcpCommunicationStructureVw>, IGenericWriteService<BcmWcpCommunicationStructureDto, BcmWcpCommunicationStructureEditDto> //BcmWcpCommunicationStructure 
    {

    }

}
