using AutoMapper;
using Logix.Application.DTOs.BCM.IAP;
using Logix.Domain.BCM.IAP;

namespace Logix.Infrastructure.Mapping.BCM.IAP
{
    public class BcmIapNcrauditorsClosingProfile : Profile
    {
        public BcmIapNcrauditorsClosingProfile()
        {
            CreateMap<BcmIapNcrauditorsClosingDto, BcmIapNcrauditorsClosing>().ReverseMap();
            CreateMap<BcmIapNcrauditorsClosingEditDto, BcmIapNcrauditorsClosing>().ReverseMap();
            CreateMap<BcmIapNcrauditorsClosingEditDto, BcmIapNcrauditorsClosingDto>().ReverseMap();
        }
    }
}
