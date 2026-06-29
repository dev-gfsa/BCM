using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Interfaces.IServices.BCM.BCP
{
    public interface IBcmBcpPlanReviewerService : IGenericQueryService<BcmBcpPlanReviewerDto, BcmBcpPlanReviewer>, IGenericWriteService<BcmBcpPlanReviewerAddDto, BcmBcpPlanReviewerEditDto> //BcpPlanReviewer 
    {
    }

}
