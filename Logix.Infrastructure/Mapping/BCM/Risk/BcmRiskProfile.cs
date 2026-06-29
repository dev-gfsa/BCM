using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskProfile : Profile
    {
        public BcmRiskProfile()
        {
            CreateMap<BcmRiskDto, BcmRisk>().ReverseMap();
            CreateMap<BcmRiskEditDto, BcmRisk>().ReverseMap();
            CreateMap<BcmRiskEditDto, BcmRiskDto>().ReverseMap();
        }
    }
}
