using AutoMapper;
using Logix.Application.DTOs.BCM.IAP;
using Logix.Domain.BCM.IAP;

namespace Logix.Infrastructure.Mapping.BCM.IAP
{
    public class BcmIapNonConfirmityClosingNcProfile : Profile
    {
        public BcmIapNonConfirmityClosingNcProfile()
        {
            CreateMap<BcmIapNonConfirmityClosingNcDto, BcmIapNonConfirmityClosingNc>().ReverseMap();
            CreateMap<BcmIapNonConfirmityClosingNcEditDto, BcmIapNonConfirmityClosingNc>().ReverseMap();
            CreateMap<BcmIapNonConfirmityClosingNcEditDto, BcmIapNonConfirmityClosingNcDto>().ReverseMap();
        }
    }
}
