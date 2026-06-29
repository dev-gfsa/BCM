using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;

using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Exercises
{
    public class CheckListExerciseChangeRecommendationProfile : Profile

    {
        public CheckListExerciseChangeRecommendationProfile()
        {
            CreateMap<BcmEtCheckListExerciseChangeRecommendationDto, BcmEtCheckListExerciseChangeRecommendation>().ReverseMap();

            CreateMap<BcmEtCheckListExerciseChangeRecommendationAddDto, BcmEtCheckListExerciseChangeRecommendation>().ReverseMap();

            CreateMap<BcmEtCheckListExerciseChangeRecommendationEditDto, BcmEtCheckListExerciseChangeRecommendation>().ReverseMap();


        }

    }



}
