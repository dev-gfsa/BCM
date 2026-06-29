using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskAcceptanceTypeProfile : Profile
    {
        public BcmRiskAcceptanceTypeProfile()
        {
            CreateMap<BcmRiskAcceptanceTypeDto, BcmRiskAcceptanceType>().ReverseMap();
            CreateMap<BcmRiskAcceptanceTypeEditDto, BcmRiskAcceptanceType>().ReverseMap();
            CreateMap<BcmRiskAcceptanceTypeEditDto, BcmRiskAcceptanceTypeDto>().ReverseMap();
        }
    }
}
