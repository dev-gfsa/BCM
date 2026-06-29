using AutoMapper;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Infrastructure.Mapping.BCM.ITDRP
{
    public class BcmItdrpPeriodicRecoverTestsTypeProfile : Profile
    {
        public BcmItdrpPeriodicRecoverTestsTypeProfile()
        {
            CreateMap<BcmItdrpPeriodicRecoverTestsTypeDto, BcmItdrpPeriodicRecoverTestsType>().ReverseMap();
            CreateMap<BcmItdrpPeriodicRecoverTestsTypeEditDto, BcmItdrpPeriodicRecoverTestsType>().ReverseMap();
        }
    }
}
