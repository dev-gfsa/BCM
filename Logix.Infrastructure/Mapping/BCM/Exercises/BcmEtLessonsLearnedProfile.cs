using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Excersise
{
    public class BcmEtLessonsLearnedProfile : Profile

    {
        public BcmEtLessonsLearnedProfile()
        {
            CreateMap<BcmEtLessonsLearnedDto, BcmEtLessonsLearned>().ReverseMap();

            CreateMap<BcmEtLessonsLearnedEditDto, BcmEtLessonsLearned>().ReverseMap();

            CreateMap<BcmEtLessonsLearnedAddDto, BcmEtLessonsLearned>().ReverseMap();


        }

    }


}
