using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskControlProfile : Profile
    {
        public BcmRiskControlProfile()
        {
            CreateMap<BcmRiskControlDto, BcmRiskControl>().ReverseMap();
            CreateMap<BcmRiskControlEditDto, BcmRiskControl>().ReverseMap();
            CreateMap<BcmRiskControlEditDto, BcmRiskControlDto>().ReverseMap();
        }
    }
}
