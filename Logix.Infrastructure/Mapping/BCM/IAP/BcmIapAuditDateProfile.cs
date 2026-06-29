using AutoMapper;
using Logix.Application.DTOs.BCM.IAP;
using Logix.Domain.BCM.IAP;

namespace Logix.Infrastructure.Mapping.BCM.IAP
{
    public class BcmIapAuditDateProfile : Profile
    {
        public BcmIapAuditDateProfile()
        {
            CreateMap<BcmIapAuditDateDto, BcmIapAuditDate>().ReverseMap();
            CreateMap<BcmIapAuditDateEditDto, BcmIapAuditDate>().ReverseMap();
            CreateMap<BcmIapAuditDateEditDto, BcmIapAuditDateDto>().ReverseMap();
        }
    }
}
