using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpResponsiblePartyService : IGenericQueryService<BcmBcpResponsiblePartyDto, BcmBcpResponsiblePartiesVw>, IGenericWriteService<BcmBcpResponsiblePartyDto, BcmBcpResponsiblePartyEditDto> //BcmBcpResponsibleParty 
    {
    }

}
