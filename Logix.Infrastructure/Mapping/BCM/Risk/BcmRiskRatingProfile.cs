using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskRatingProfile : Profile
    {
        public BcmRiskRatingProfile()
        {
            CreateMap<BcmRiskRatingDto, BcmRiskRating>().ReverseMap();
            CreateMap<BcmRiskRatingEditDto, BcmRiskRating>().ReverseMap();
            CreateMap<BcmRiskRatingEditDto, BcmRiskRatingDto>().ReverseMap();
        }
    }
}
