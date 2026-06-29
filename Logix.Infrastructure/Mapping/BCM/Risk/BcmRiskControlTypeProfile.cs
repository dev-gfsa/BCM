using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskControlTypeProfile : Profile
    {
        public BcmRiskControlTypeProfile()
        {
            CreateMap<BcmRiskControlTypeDto, BcmRiskControlType>().ReverseMap();
            CreateMap<BcmRiskControlTypeEditDto, BcmRiskControlType>().ReverseMap();
            CreateMap<BcmRiskControlTypeEditDto, BcmRiskControlTypeDto>().ReverseMap();
        }
    }
}
