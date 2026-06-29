using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Excersise;

namespace Logix.Infrastructure.Mapping.BCM.Excersise
{
    public class BcmEtExercisesRecordProfile : Profile

    {
        public BcmEtExercisesRecordProfile()
        {
            CreateMap<BcmEtExercisesRecordDto, BcmEtExercisesRecord>().ReverseMap();

            CreateMap<BcmEtExercisesRecordAddDto, BcmEtExercisesRecord>().ReverseMap();

            CreateMap<BcmEtExercisesRecordEditDto, BcmEtExercisesRecord>().ReverseMap();


        }

    }


}
