using AutoMapper;
using Logix.Application.DTOs.BCM.IAP;
using Logix.Domain.BCM.IAP;

namespace Logix.Infrastructure.Mapping.BCM.IAP
{
    public class BcmIapNcrauditorProfile : Profile
    {
        public BcmIapNcrauditorProfile()
        {
            CreateMap<BcmIapNcrauditorDto, BcmIapNcrauditor>().ReverseMap();
            CreateMap<BcmIapNcrauditorEditDto, BcmIapNcrauditor>().ReverseMap();
            CreateMap<BcmIapNcrauditorEditDto, BcmIapNcrauditorDto>().ReverseMap();
        }
    }
}
