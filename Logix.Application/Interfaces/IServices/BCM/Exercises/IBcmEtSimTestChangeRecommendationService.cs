using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Interfaces.IServices.BCM.Exercises
{
    public interface IBcmEtSimTestChangeRecommendationService : IGenericQueryService<BcmEtSimTestChangeRecommendationDto, BcmEtSimTestChangeRecommendation>, IGenericWriteService<BcmEtSimTestChangeRecommendationAddDto, BcmEtSimTestChangeRecommendationEditDto>
    {

    }

}
