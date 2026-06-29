using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpResponsiblePartyTypeService : IGenericQueryService<BcmBcpResponsiblePartyTypeDto, BcmBcpResponsiblePartyType>, IGenericWriteService<BcmBcpResponsiblePartyTypeAddDto, BcmBcpResponsiblePartyTypeEditDto> //BcpResponsiblePartyType 
    {
    }

}
