using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpPlanAuthorService : IGenericQueryService<BcmBcpPlanAuthorDto, BcmBcpPlanAuthor>, IGenericWriteService<BcmBcpPlanAuthorAddDto, BcmBcpPlanAuthorEditDto> //BcpPlanAuthor 
    {
    }

}
