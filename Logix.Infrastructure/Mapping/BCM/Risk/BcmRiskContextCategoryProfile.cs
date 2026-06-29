using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskContextCategoryProfile : Profile
    {
        public BcmRiskContextCategoryProfile()
        {
            CreateMap<BcmRiskContextCategoryDto, BcmRiskContextCategory>().ReverseMap();
            CreateMap<BcmRiskContextCategoryEditDto, BcmRiskContextCategory>().ReverseMap();
            CreateMap<BcmRiskContextCategoryEditDto, BcmRiskContextCategoryDto>().ReverseMap();
        }
    }
}
