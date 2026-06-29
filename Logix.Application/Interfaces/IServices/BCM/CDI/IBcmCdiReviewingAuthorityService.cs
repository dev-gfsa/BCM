using Logix.Application.DTOs.BCM.CDI;
using Logix.Domain.BCM.CDI;

namespace Logix.Application.Interfaces.IServices.BCM.CDI

{
    public interface IBcmCdiReviewingAuthorityService : IGenericQueryService<BcmCdiReviewingAuthorityDto, BcmCdiReviewingAuthorityVw>, IGenericWriteService<BcmCdiReviewingAuthorityAddDto, BcmCdiReviewingAuthorityEditDto> //BcmCdiReviewingAuthority 
    {

    }
}
