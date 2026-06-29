using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Exercises
{
    public partial class BcmEtCallTreeExerciseListBProfile : Profile

    {
        public BcmEtCallTreeExerciseListBProfile()
        {
            CreateMap<BcmEtCallTreeExerciseListBDto, BcmEtCallTreeExerciseListB>().ReverseMap();

            CreateMap<BcmEtCallTreeExerciseListBAddDto, BcmEtCallTreeExerciseListB>().ReverseMap();

            CreateMap<BcmEtCallTreeExerciseListBEditDto, BcmEtCallTreeExerciseListB>().ReverseMap();


        }


    }
}
