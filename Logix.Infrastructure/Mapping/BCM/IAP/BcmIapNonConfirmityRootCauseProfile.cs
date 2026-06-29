using AutoMapper;
using Logix.Application.DTOs.BCM.IAP;
using Logix.Domain.BCM.IAP;

namespace Logix.Infrastructure.Mapping.BCM.IAP
{
    public class BcmIapNonConfirmityRootCauseProfile : Profile
    {
        public BcmIapNonConfirmityRootCauseProfile()
        {
            CreateMap<BcmIapNonConfirmityRootCauseDto, BcmIapNonConfirmityRootCause>().ReverseMap();
            CreateMap<BcmIapNonConfirmityRootCauseEditDto, BcmIapNonConfirmityRootCause>().ReverseMap();
            CreateMap<BcmIapNonConfirmityRootCauseEditDto, BcmIapNonConfirmityRootCauseDto>().ReverseMap();
        }
    }
}
