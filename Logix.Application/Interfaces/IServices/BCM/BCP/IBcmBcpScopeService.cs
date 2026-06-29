using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpScopeService : IGenericQueryService<BcmBcpScopeDto, BcmBcpScope>, IGenericWriteService<BcmBcpScopeDto, BcmBcpScopeEditDto> //BcmBcpScope 
    {
    }

}
