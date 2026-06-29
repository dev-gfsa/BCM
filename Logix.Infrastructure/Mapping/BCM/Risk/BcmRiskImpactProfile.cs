using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskImpactProfile : Profile
    {
        public BcmRiskImpactProfile()
        {
            CreateMap<BcmRiskImpactDto, BcmRiskImpact>().ReverseMap();
            CreateMap<BcmRiskImpactEditDto, BcmRiskImpact>().ReverseMap();
            CreateMap<BcmRiskImpactEditDto, BcmRiskImpactDto>().ReverseMap();
        }
    }
}
