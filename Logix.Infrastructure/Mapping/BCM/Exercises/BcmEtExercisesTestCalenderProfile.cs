using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Excersise;

namespace Logix.Infrastructure.Mapping.BCM.Excersise
{
    public class BcmEtExercisesTestCalenderProfile : Profile

    {
        public BcmEtExercisesTestCalenderProfile()
        {
            CreateMap<BcmEtExercisesTestCalenderDto, BcmEtExercisesTestCalender>().ReverseMap();

            CreateMap<BcmEtExercisesTestCalenderAddDto, BcmEtExercisesTestCalender>().ReverseMap();

            CreateMap<BcmEtExercisesTestCalenderEditDto, BcmEtExercisesTestCalender>().ReverseMap();


        }

    }


}
