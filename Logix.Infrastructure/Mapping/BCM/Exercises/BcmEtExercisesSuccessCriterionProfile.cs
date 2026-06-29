using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Excersise;

namespace Logix.Infrastructure.Mapping.BCM.Excersise
{
    public class BcmEtExercisesSuccessCriterionProfile : Profile

    {
        public BcmEtExercisesSuccessCriterionProfile()
        {
            CreateMap<BcmEtExercisesSuccessCriterionDto, BcmEtExercisesSuccessCriterion>().ReverseMap();

            CreateMap<BcmEtExercisesSuccessCriterionAddDto, BcmEtExercisesSuccessCriterion>().ReverseMap();

            CreateMap<BcmEtExercisesSuccessCriterionEditDto, BcmEtExercisesSuccessCriterion>().ReverseMap();


        }

    }


}
