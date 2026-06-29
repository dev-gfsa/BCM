using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Exercises
{
    public partial class BcmEtCalenderYearProfile : Profile

    {
        public BcmEtCalenderYearProfile()
        {
            CreateMap<BcmEtCalenderYearDto, BcmEtCalenderYear>().ReverseMap();

            CreateMap<BcmEtCalenderYearAddDto, BcmEtCalenderYear>().ReverseMap();

            CreateMap<BcmEtCalenderYearEditeDto, BcmEtCalenderYear>().ReverseMap();


        }


    }
}
