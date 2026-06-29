using AutoMapper;
using Logix.Application.DTOs.BCM.IAP;
using Logix.Domain.BCM.IAP;

namespace Logix.Infrastructure.Mapping.BCM.IAP
{
    public class BcmIapAuditPlanProfile : Profile
    {
        public BcmIapAuditPlanProfile()
        {
            CreateMap<BcmIapAuditPlanDto, BcmIapAuditPlan>().ReverseMap();
            CreateMap<BcmIapAuditPlanEditDto, BcmIapAuditPlan>().ReverseMap();
            CreateMap<BcmIapAuditPlanEditDto, BcmIapAuditPlanDto>().ReverseMap();
            CreateMap<BcmIapAuditPlanAddDto, BcmIapAuditPlan>().ReverseMap();
        }
    }
}
