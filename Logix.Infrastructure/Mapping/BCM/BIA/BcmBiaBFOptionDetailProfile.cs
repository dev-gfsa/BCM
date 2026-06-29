using AutoMapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Infrastructure.Mapping.BCM.BIA
{
    public class BcmBiaBFOptionDetailProfile : Profile //BiaBFOptionDetail 
    {
        public BcmBiaBFOptionDetailProfile()
        {
            CreateMap<BcmBiaBFOptionDetailDto, BcmBiaBFOptionDetail>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBiaBFOptionDetailAddDto, BcmBiaBFOptionDetail>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaBFOptionDetailEditDto, BcmBiaBFOptionDetail>().ReverseMap();
        }
    }
}
