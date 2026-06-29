using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Excersise
{
    public class BcmEtCallTreeExerciseListumProfile : Profile

    {
        public BcmEtCallTreeExerciseListumProfile()
        {
            CreateMap<BcmEtCallTreeExerciseListumDto, BcmEtCallTreeExerciseListum>().ReverseMap();

            CreateMap<BcmEtCallTreeExerciseListumAddDto, BcmEtCallTreeExerciseListum>().ReverseMap();

            CreateMap<BcmEtCallTreeExerciseListumEditDto, BcmEtCallTreeExerciseListum>().ReverseMap();


        }

    }


}
