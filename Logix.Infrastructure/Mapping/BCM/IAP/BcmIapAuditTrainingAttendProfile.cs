using AutoMapper;
using Logix.Application.DTOs.BCM.IAP;
using Logix.Domain.BCM.IAP;

namespace Logix.Infrastructure.Mapping.BCM.IAP
{
    public class BcmIapAuditTrainingAttendProfile : Profile
    {
        public BcmIapAuditTrainingAttendProfile()
        {
            CreateMap<BcmIapAuditTrainingAttendDto, BcmIapAuditTrainingAttend>().ReverseMap();
            CreateMap<BcmIapAuditTrainingAttendEditDto, BcmIapAuditTrainingAttend>().ReverseMap();
            CreateMap<BcmIapAuditTrainingAttendEditDto, BcmIapAuditTrainingAttendDto>().ReverseMap();
        }
    }
}
