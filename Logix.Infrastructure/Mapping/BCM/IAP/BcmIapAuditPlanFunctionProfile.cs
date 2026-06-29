using AutoMapper;
using Logix.Application.DTOs.BCM.IAP;
using Logix.Domain.BCM.IAP;

namespace Logix.Infrastructure.Mapping.BCM.IAP
{
    public class BcmIapAuditPlanFunctionProfile : Profile
    {
        public BcmIapAuditPlanFunctionProfile()
        {
            CreateMap<BcmIapAuditPlanFunctionDto, BcmIapAuditPlanFunction>().ReverseMap();
            CreateMap<BcmIapAuditPlanFunctionEditDto, BcmIapAuditPlanFunction>().ReverseMap();
            CreateMap<BcmIapAuditPlanFunctionEditDto, BcmIapAuditPlanFunctionDto>().ReverseMap();
        }
    }
}
