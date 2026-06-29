using Logix.Application.DTOs.BCM.CDI;
using Logix.Domain.BCM.CDI;

namespace Logix.Application.Interfaces.IServices.BCM.CDI
{
    public interface IBcmCdiApprovingAuthorityService : IGenericQueryService<BcmCdiApprovingAuthorityDto, BcmCdiApprovingAuthorityVw>, IGenericWriteService<BcmCdiApprovingAuthorityAddDto, BcmCdiApprovingAuthorityEditDto> //BcmCdiApprovingAuthority 
    {

    }
}
