using AutoMapper;
using Logix.Application.DTOs.BCM.IAP;
using Logix.Domain.BCM.IAP;

namespace Logix.Infrastructure.Mapping.BCM.IAP
{
    public class BcmIapAuditscheduleProfile : Profile
    {
        public BcmIapAuditscheduleProfile()
        {
            CreateMap<BcmIapAuditscheduleDto, BcmIapAuditschedule>().ReverseMap();
            CreateMap<BcmIapAuditscheduleEditDto, BcmIapAuditschedule>().ReverseMap();
            CreateMap<BcmIapAuditscheduleEditDto, BcmIapAuditscheduleDto>().ReverseMap();
        }
    }
}
