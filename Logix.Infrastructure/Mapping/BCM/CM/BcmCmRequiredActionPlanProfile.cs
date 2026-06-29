using AutoMapper;
using Logix.Application.DTOs.BCM.CM;
using Logix.Domain.BCM.CM;

namespace Logix.Infrastructure.Mapping.BCM.CM
{
    public class BcmCmRequiredActionPlanProfile : Profile
    {
        public BcmCmRequiredActionPlanProfile()
        {
            CreateMap<BcmCmRequiredActionPlanDto, BcmCmRequiredActionPlan>().ReverseMap();
            CreateMap<BcmCmRequiredActionPlanAddDto, BcmCmRequiredActionPlan>().ReverseMap();
            CreateMap<BcmCmRequiredActionPlanEditDto, BcmCmRequiredActionPlan>().ReverseMap();
        }
    }
}
