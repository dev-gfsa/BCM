using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Application.Interfaces.IServices.BCM.Risk
{
    public interface IBcmRiskInterestedPartyService : IGenericQueryService<BcmRiskInterestedPartyDto, BcmRiskInterestedPartiesVw>, IGenericWriteService<BcmRiskInterestedPartyDto, BcmRiskInterestedPartyEditDto>
    {
    }
}
