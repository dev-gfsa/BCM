using AutoMapper;
using Logix.Application.DTOs.BCA;
using Logix.Domain.BCA;

namespace Logix.Infrastructure.Mapping.IMP
{
    public class BcmBcaImprovementActionPlanPrepareProfile : Profile
    {
        public BcmBcaImprovementActionPlanPrepareProfile()
        {
            CreateMap<BcmBcaImprovementActionPlanPrepareDto, BcmBcaImprovementActionPlanPrepare>().ReverseMap();
            CreateMap<BcmBcaImprovementActionPlanPrepareEditDto, BcmBcaImprovementActionPlanPrepare>().ReverseMap();
            CreateMap<BcmBcaImprovementActionPlanPrepareEditDto, BcmBcaImprovementActionPlanPrepareDto>().ReverseMap();
        }
    }
}
