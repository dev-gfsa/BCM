using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskImpactsCategoryProfile : Profile
    {
        public BcmRiskImpactsCategoryProfile()
        {
            CreateMap<BcmRiskImpactsCategoryDto, BcmRiskImpactsCategory>().ReverseMap();
            CreateMap<BcmRiskImpactsCategoryEditDto, BcmRiskImpactsCategory>().ReverseMap();
            CreateMap<BcmRiskImpactsCategoryEditDto, BcmRiskImpactsCategoryDto>().ReverseMap();
        }
    }
}
