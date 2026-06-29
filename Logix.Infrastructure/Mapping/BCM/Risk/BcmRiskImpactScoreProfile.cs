using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskImpactScoreProfile : Profile
    {
        public BcmRiskImpactScoreProfile()
        {
            CreateMap<BcmRiskImpactScoreDto, BcmRiskImpactScore>().ReverseMap();
            CreateMap<BcmRiskImpactScoreEditDto, BcmRiskImpactScore>().ReverseMap();
            CreateMap<BcmRiskImpactScoreEditDto, BcmRiskImpactScoreDto>().ReverseMap();
        }
    }
}
