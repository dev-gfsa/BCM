using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Interfaces.IServices.BCM.BIA
{
    public interface IBcmBiaReferenceService : IGenericQueryService<BcmBiaReferenceDto, BcmBiaReference>, IGenericWriteService<BcmBiaReferenceAddDto, BcmBiaReferenceEditDto> //BiaReference 
    {
    }

}
