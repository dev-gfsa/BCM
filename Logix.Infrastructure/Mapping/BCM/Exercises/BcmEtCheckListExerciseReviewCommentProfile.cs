using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;

using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Exercises
{
    public class BcmEtCheckListExerciseReviewCommentProfile : Profile

    {
        public BcmEtCheckListExerciseReviewCommentProfile()
        {
            CreateMap<BcmEtCheckListExerciseReviewCommentDto, BcmEtCheckListExerciseReviewComment>().ReverseMap();

            CreateMap<BcmEtCheckListExerciseReviewCommentAddDto, BcmEtCheckListExerciseReviewComment>().ReverseMap();

            CreateMap<BcmEtCheckListExerciseReviewCommentEditDto, BcmEtCheckListExerciseReviewComment>().ReverseMap();


        }

    }



}
