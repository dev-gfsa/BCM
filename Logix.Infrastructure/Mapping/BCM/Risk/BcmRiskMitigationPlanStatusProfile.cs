using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskMitigationPlanStatusProfile : Profile
    {
        public BcmRiskMitigationPlanStatusProfile()
        {
            CreateMap<BcmRiskMitigationPlanStatusDto, BcmRiskMitigationPlanStatus>().ReverseMap();
            CreateMap<BcmRiskMitigationPlanStatusEditDto, BcmRiskMitigationPlanStatus>().ReverseMap();
            CreateMap<BcmRiskMitigationPlanStatusEditDto, BcmRiskMitigationPlanStatusDto>().ReverseMap();
        }
    }
}
