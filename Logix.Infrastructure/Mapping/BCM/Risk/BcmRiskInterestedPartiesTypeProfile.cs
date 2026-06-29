using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskInterestedPartiesTypeProfile : Profile
    {
        public BcmRiskInterestedPartiesTypeProfile()
        {
            CreateMap<BcmRiskInterestedPartiesTypeDto, BcmRiskInterestedPartiesType>().ReverseMap();
            CreateMap<BcmRiskInterestedPartiesTypeEditDto, BcmRiskInterestedPartiesType>().ReverseMap();
            CreateMap<BcmRiskInterestedPartiesTypeEditDto, BcmRiskInterestedPartiesTypeDto>().ReverseMap();
        }
    }
}
