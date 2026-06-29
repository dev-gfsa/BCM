using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskRelatedProcessProfile : Profile
    {
        public BcmRiskRelatedProcessProfile()
        {
            CreateMap<BcmRiskRelatedProcessDto, BcmRiskRelatedProcess>().ReverseMap();
            CreateMap<BcmRiskRelatedProcessEditDto, BcmRiskRelatedProcess>().ReverseMap();
            CreateMap<BcmRiskRelatedProcessEditDto, BcmRiskRelatedProcessDto>().ReverseMap();
        }
    }
}
