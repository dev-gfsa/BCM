using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Interfaces.IServices.BCM.BIA
{
    public interface IBcmBiaReviewerService : IGenericQueryService<BcmBiaReviewerDto, BcmBiaReviewer>, IGenericWriteService<BcmBiaReviewerAddDto, BcmBiaReviewerEditDto> //BiaReviewer 
    {
    }

}
