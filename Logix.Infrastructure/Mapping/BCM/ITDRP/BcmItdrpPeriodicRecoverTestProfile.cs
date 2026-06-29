using AutoMapper;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Infrastructure.Mapping.BCM.ITDRP
{
    public class BcmItdrpPeriodicRecoverTestProfile : Profile
    {
        public BcmItdrpPeriodicRecoverTestProfile()
        {
            CreateMap<BcmItdrpPeriodicRecoverTestDto, BcmItdrpPeriodicRecoverTest>().ReverseMap();
            CreateMap<BcmItdrpPeriodicRecoverTestEditDto, BcmItdrpPeriodicRecoverTest>().ReverseMap();
        }
    }
}
