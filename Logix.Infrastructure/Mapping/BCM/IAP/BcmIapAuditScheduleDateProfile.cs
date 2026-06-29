using AutoMapper;
using Logix.Application.DTOs.BCM.IAP;
using Logix.Domain.BCM.IAP;

namespace Logix.Infrastructure.Mapping.BCM.IAP
{
    public class BcmIapAuditScheduleDateProfile : Profile
    {
        public BcmIapAuditScheduleDateProfile()
        {
            CreateMap<BcmIapAuditScheduleDateDto, BcmIapAuditScheduleDate>().ReverseMap();
            CreateMap<BcmIapAuditScheduleDateEditDto, BcmIapAuditScheduleDate>().ReverseMap();
            CreateMap<BcmIapAuditScheduleDateEditDto, BcmIapAuditScheduleDateDto>().ReverseMap();
        }
    }
}
