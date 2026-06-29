using AutoMapper;
using Logix.Application.DTOs.BCA;
using Logix.Domain.BCA;

namespace Logix.Infrastructure.Mapping.IMP
{
    public class BcmBcaImprovementActionPlanDetailProfile : Profile
    {
        public BcmBcaImprovementActionPlanDetailProfile()
        {
            CreateMap<BcmBcaImprovementActionPlanDetailDto, BcmBcaImprovementActionPlanDetail>().ReverseMap();
            CreateMap<BcmBcaImprovementActionPlanDetailEditDto, BcmBcaImprovementActionPlanDetail>().ReverseMap();
            CreateMap<BcmBcaImprovementActionPlanDetailEditDto, BcmBcaImprovementActionPlanDetailDto>().ReverseMap();
        }
    }
}
