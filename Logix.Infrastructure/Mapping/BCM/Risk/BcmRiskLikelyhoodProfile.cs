using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskLikelyhoodProfile : Profile
    {
        public BcmRiskLikelyhoodProfile()
        {
            CreateMap<BcmRiskLikelyhoodDto, BcmRiskLikelyhood>().ReverseMap();
            CreateMap<BcmRiskLikelyhoodEditDto, BcmRiskLikelyhood>().ReverseMap();
            CreateMap<BcmRiskLikelyhoodEditDto, BcmRiskLikelyhoodDto>().ReverseMap();
        }
    }
}
