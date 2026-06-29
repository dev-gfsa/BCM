using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Exercises
{
    public partial class BcmEtExerciseProfile : Profile

    {
        public BcmEtExerciseProfile()
        {
            CreateMap<BcmEtExerciseDto, BcmEtExercise>().ReverseMap();

            CreateMap<BcmEtExerciseAddDto, BcmEtExercise>().ReverseMap();

            CreateMap<BcmEtExerciseEditDto, BcmEtExercise>().ReverseMap();


        }


    }
}
