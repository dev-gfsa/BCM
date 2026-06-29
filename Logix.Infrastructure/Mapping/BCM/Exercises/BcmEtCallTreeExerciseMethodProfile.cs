using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Excersise
{
    public class BcmEtCallTreeExerciseMethodProfile : Profile

    {
        public BcmEtCallTreeExerciseMethodProfile()
        {
            CreateMap<BcmEtCallTreeExerciseMethodDto, BcmEtCallTreeExerciseMethod>().ReverseMap();

            CreateMap<BcmEtCallTreeExerciseMethodAddDto, BcmEtCallTreeExerciseMethod>().ReverseMap();

            CreateMap<BcmEtCallTreeExerciseMethodEditDto, BcmEtCallTreeExerciseMethod>().ReverseMap();


        }

    }


}
