using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;

using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Exercises
{
    public class BcmEtSimTestChangeRecommendationProfile : Profile

    {
        public BcmEtSimTestChangeRecommendationProfile()
        {
            CreateMap<BcmEtSimTestChangeRecommendationDto, BcmEtSimTestChangeRecommendation>().ReverseMap();

            CreateMap<BcmEtSimTestChangeRecommendationAddDto, BcmEtSimTestChangeRecommendation>().ReverseMap();

            CreateMap<BcmEtSimTestChangeRecommendationEditDto, BcmEtSimTestChangeRecommendation>().ReverseMap();


        }

    }



}
