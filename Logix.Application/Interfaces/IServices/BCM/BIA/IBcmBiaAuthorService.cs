using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Interfaces.IServices.BCM.BIA
{
    public interface IBcmBiaAuthorService : IGenericQueryService<BcmBiaAuthorDto, BcmBiaAuthor>, IGenericWriteService<BcmBiaAuthorAddDto, BcmBiaAuthorEditDto> //BiaAuthor 
    {
    }

}
