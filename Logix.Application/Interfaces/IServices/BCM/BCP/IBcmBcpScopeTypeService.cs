using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpScopeTypeService : IGenericQueryService<BcmBcpScopeTypeDto, BcmBcpScopeType>, IGenericWriteService<BcmBcpScopeTypeAddDto, BcmBcpScopeTypeEditDto> //BcpScopeType 
    {
    }

}
