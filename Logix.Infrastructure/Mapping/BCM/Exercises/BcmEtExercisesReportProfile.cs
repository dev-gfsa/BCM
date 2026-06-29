using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Excersise;

namespace Logix.Infrastructure.Mapping.BCM.Excersise
{
    public class BcmEtExercisesReportProfile : Profile

    {
        public BcmEtExercisesReportProfile()
        {
            CreateMap<BcmEtExercisesReportDto, BcmEtExercisesReport>().ReverseMap();

            CreateMap<BcmEtExercisesReportAddDto, BcmEtExercisesReport>().ReverseMap();

            CreateMap<BcmEtExercisesReportEditDto, BcmEtExercisesReport>().ReverseMap();


        }

    }


}
