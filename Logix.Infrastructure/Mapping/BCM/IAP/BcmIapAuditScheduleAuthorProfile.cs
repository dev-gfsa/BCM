using AutoMapper;
using Logix.Application.DTOs.BCM.IAP;
using Logix.Domain.BCM.IAP;

namespace Logix.Infrastructure.Mapping.BCM.IAP
{
    public class BcmIapAuditScheduleAuthorProfile : Profile
    {
        public BcmIapAuditScheduleAuthorProfile()
        {
            CreateMap<BcmIapAuditScheduleAuthorDto, BcmIapAuditScheduleAuthor>().ReverseMap();
            CreateMap<BcmIapAuditScheduleAuthorEditDto, BcmIapAuditScheduleAuthor>().ReverseMap();
            CreateMap<BcmIapAuditScheduleAuthorEditDto, BcmIapAuditScheduleAuthorDto>().ReverseMap();
        }
    }
}
