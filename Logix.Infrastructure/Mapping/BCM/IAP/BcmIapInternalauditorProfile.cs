using AutoMapper;
using Logix.Application.DTOs.BCM.IAP;
using Logix.Domain.BCM.IAP;

namespace Logix.Infrastructure.Mapping.BCM.IAP
{
    public class BcmIapInternalauditorProfile : Profile
    {
        public BcmIapInternalauditorProfile()
        {
            CreateMap<BcmIapInternalauditorDto, BcmIapInternalauditor>().ReverseMap();
            CreateMap<BcmIapInternalauditorEditDto, BcmIapInternalauditor>().ReverseMap();
            CreateMap<BcmIapInternalauditorEditDto, BcmIapInternalauditorDto>().ReverseMap();
        }
    }
}
