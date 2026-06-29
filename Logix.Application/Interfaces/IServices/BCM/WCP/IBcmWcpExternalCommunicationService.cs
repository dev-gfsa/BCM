using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Application.Interfaces.IServices.BCM.WCP


{
    public interface IBcmWcpExternalCommunicationService : IGenericQueryService<BcmWcpExternalCommunicationDto, BcmWcpExternalCommunicationVw>, IGenericWriteService<BcmWcpExternalCommunicationDto, BcmWcpExternalCommunicationEditDto> //BcmWcpExternalCommunication 
    {


    }

}
