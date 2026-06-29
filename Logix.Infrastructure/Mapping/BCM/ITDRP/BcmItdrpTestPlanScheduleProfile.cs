using AutoMapper;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Infrastructure.Mapping.BCM.ITDRP
{
    public class BcmItdrpTestPlanScheduleProfile : Profile
    {
        public BcmItdrpTestPlanScheduleProfile()
        {
            CreateMap<BcmItdrpTestPlanScheduleDto, BcmItdrpTestPlanSchedule>().ReverseMap();
            CreateMap<BcmItdrpTestPlanScheduleEditDto, BcmItdrpTestPlanSchedule>().ReverseMap();
            CreateMap<BcmItdrpTestPlanScheduleEditDto, BcmItdrpTestPlanScheduleDto>().ReverseMap();
        }
    }
}
