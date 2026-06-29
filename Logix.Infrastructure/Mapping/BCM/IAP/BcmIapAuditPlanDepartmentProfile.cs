using AutoMapper;
using Logix.Application.DTOs.BCM.IAP;
using Logix.Domain.BCM.IAP;

namespace Logix.Infrastructure.Mapping.BCM.IAP
{
    public class BcmIapAuditPlanDepartmentProfile : Profile
    {
        public BcmIapAuditPlanDepartmentProfile()
        {
            CreateMap<BcmIapAuditPlanDepartmentDto, BcmIapAuditPlanDepartment>().ReverseMap();
            CreateMap<BcmIapAuditPlanDepartmentEditDto, BcmIapAuditPlanDepartment>().ReverseMap();
            CreateMap<BcmIapAuditPlanDepartmentEditDto, BcmIapAuditPlanDepartmentDto>().ReverseMap();
        }
    }
}
