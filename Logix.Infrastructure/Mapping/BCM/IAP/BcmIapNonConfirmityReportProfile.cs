using AutoMapper;
using Logix.Application.DTOs.BCM.IAP;
using Logix.Domain.BCM.IAP;

namespace Logix.Infrastructure.Mapping.BCM.IAP
{
    public class BcmIapNonConfirmityReportProfile : Profile
    {
        public BcmIapNonConfirmityReportProfile()
        {
            CreateMap<BcmIapNonConfirmityReportDto, BcmIapNonConfirmityReport>().ReverseMap();
            CreateMap<BcmIapNonConfirmityReportEditDto, BcmIapNonConfirmityReport>().ReverseMap();
            CreateMap<BcmIapNonConfirmityReportEditDto, BcmIapNonConfirmityReportDto>().ReverseMap();
        }
    }
}
