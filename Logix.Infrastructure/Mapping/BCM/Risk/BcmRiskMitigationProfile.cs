using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskMitigationProfile : Profile
    {
        public BcmRiskMitigationProfile()
        {
            CreateMap<BcmRiskMitigationDto, BcmRiskMitigation>().ReverseMap();
            CreateMap<BcmRiskMitigationEditDto, BcmRiskMitigation>().ReverseMap();
            CreateMap<BcmRiskMitigationEditDto, BcmRiskMitigationDto>().ReverseMap();
        }
    }
}
