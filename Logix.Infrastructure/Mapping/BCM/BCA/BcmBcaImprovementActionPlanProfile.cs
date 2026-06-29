using AutoMapper;
using Logix.Application.DTOs.BCA;
using Logix.Domain.BCA;

namespace Logix.Infrastructure.Mapping.IMP
{
    public class BcmBcaImprovementActionPlanProfile : Profile
    {
        public BcmBcaImprovementActionPlanProfile()
        {
            CreateMap<BcmBcaImprovementActionPlanDto, BcmBcaImprovementActionPlan>().ReverseMap();
            CreateMap<BcmBcaImprovementActionPlanEditDto, BcmBcaImprovementActionPlan>().ReverseMap();
            CreateMap<BcmBcaImprovementActionPlanEditDto, BcmBcaImprovementActionPlanDto>().ReverseMap();
        }
    }
}
