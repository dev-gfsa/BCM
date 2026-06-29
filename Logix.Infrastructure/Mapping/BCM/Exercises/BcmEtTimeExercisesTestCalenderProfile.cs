using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Excersise;

namespace Logix.Infrastructure.Mapping.BCM.Excersise
{
    public class BcmEtTimeExercisesTestCalenderProfile : Profile

    {
        public BcmEtTimeExercisesTestCalenderProfile()
        {
            CreateMap<BcmEtTimeExercisesTestCalenderDto, BcmEtTimeExercisesTestCalender>().ReverseMap();

            CreateMap<BcmEtTimeExercisesTestCalenderAddDto, BcmEtTimeExercisesTestCalender>().ReverseMap();

            CreateMap<BcmEtTimeExercisesTestCalenderEditDto, BcmEtTimeExercisesTestCalender>().ReverseMap();


        }

    }


}
