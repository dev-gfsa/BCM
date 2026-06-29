using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskEffectivnessProfile : Profile
    {
        public BcmRiskEffectivnessProfile()
        {
            CreateMap<BcmRiskEffectivnessDto, BcmRiskEffectivness>().ReverseMap();
            CreateMap<BcmRiskEffectivnessEditDto, BcmRiskEffectivness>().ReverseMap();
            CreateMap<BcmRiskEffectivnessEditDto, BcmRiskEffectivnessDto>().ReverseMap();
        }
    }
}
