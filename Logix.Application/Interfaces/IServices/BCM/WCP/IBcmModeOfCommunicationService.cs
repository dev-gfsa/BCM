
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Application.Interfaces.IServices.BCM.WCP

{
    public interface IBcmModeOfCommunicationService : IGenericQueryService<BcmModeOfCommunicationDto, BcmModeOfCommunication>, IGenericWriteService<BcmModeOfCommunicationAddDto, BcmModeOfCommunicationEditDto> //BcmModeOfCommunication 
    {


    }

}
