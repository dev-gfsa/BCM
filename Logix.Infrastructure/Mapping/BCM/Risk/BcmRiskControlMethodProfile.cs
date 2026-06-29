using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskControlMethodProfile : Profile
    {
        public BcmRiskControlMethodProfile()
        {
            CreateMap<BcmRiskControlMethodDto, BcmRiskControlMethod>().ReverseMap();
            CreateMap<BcmRiskControlMethodEditDto, BcmRiskControlMethod>().ReverseMap();
            CreateMap<BcmRiskControlMethodEditDto, BcmRiskControlMethodDto>().ReverseMap();
        }
    }
}
