using AutoMapper;
using Logix.Application.DTOs.BCM.IAP;
using Logix.Domain.BCM.IAP;

namespace Logix.Infrastructure.Mapping.BCM.IAP
{
    public class BcmIapNonConfirmityCorrectiveActionProfile : Profile
    {
        public BcmIapNonConfirmityCorrectiveActionProfile()
        {
            CreateMap<BcmIapNonConfirmityCorrectiveActionDto, BcmIapNonConfirmityCorrectiveAction>().ReverseMap();
            CreateMap<BcmIapNonConfirmityCorrectiveActionEditDto, BcmIapNonConfirmityCorrectiveAction>().ReverseMap();
            CreateMap<BcmIapNonConfirmityCorrectiveActionEditDto, BcmIapNonConfirmityCorrectiveActionDto>().ReverseMap();
        }
    }
}
