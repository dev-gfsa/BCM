using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskRelatedPolicyProfile : Profile
    {
        public BcmRiskRelatedPolicyProfile()
        {
            CreateMap<BcmRiskRelatedPolicyDto, BcmRiskRelatedPolicy>().ReverseMap();
            CreateMap<BcmRiskRelatedPolicyEditDto, BcmRiskRelatedPolicy>().ReverseMap();
            CreateMap<BcmRiskRelatedPolicyEditDto, BcmRiskRelatedPolicyDto>().ReverseMap();
        }
    }
}
