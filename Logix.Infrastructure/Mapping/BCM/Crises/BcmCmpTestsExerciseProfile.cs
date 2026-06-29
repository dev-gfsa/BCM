using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpTestsExerciseProfile : Profile

    {
        public BcmCmpTestsExerciseProfile()
        {
            CreateMap<BcmCmpTestsExerciseDto, BcmCmpTestsExercise>().ReverseMap();

            CreateMap<BcmCmpTestsExerciseAddDto, BcmCmpTestsExercise>().ReverseMap();

            CreateMap<BcmCmpTestsExerciseEditDto, BcmCmpTestsExercise>().ReverseMap();


        }

    }


}
