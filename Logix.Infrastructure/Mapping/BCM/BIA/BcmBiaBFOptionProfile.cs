using AutoMapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Infrastructure.Mapping.BCM.BIA
{
    public class BcmBiaBFOptionProfile : Profile //BiaBFOption 
    {
        public BcmBiaBFOptionProfile()
        {
            CreateMap<BcmBiaBFOptionDto, BcmBiaBFOption>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBiaBFOptionAddDto, BcmBiaBFOption>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaBFOptionEditDto, BcmBiaBFOption>().ReverseMap();
        }
    }
}
