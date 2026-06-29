using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Excersise
{
    public partial class BcmEtCheckListExerciseMethodProfile : Profile

    {
        public BcmEtCheckListExerciseMethodProfile()
        {
            CreateMap<BcmEtCheckListExerciseMethodDto, BcmEtCheckListExerciseMethod>().ReverseMap();

            CreateMap<BcmEtCheckListExerciseMethodAddDto, BcmEtCheckListExerciseMethod>().ReverseMap();

            CreateMap<BcmEtCheckListExerciseMethodEditDto, BcmEtCheckListExerciseMethod>().ReverseMap();


        }


    }
}
