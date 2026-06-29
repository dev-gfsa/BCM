using AutoMapper;
using Logix.Application.DTOs.BCM.Pro;
using Logix.Domain.BCM.Pro;

namespace Logix.Infrastructure.Mapping.BCM.Pro
{
    public class BcmProActivityPersonsInvolveProfile : Profile //ProActivityPersonsInvolve
    {
        public BcmProActivityPersonsInvolveProfile()
        {
            CreateMap<BcmProActivityPersonsInvolveDto, BcmProActivityPersonsInvolve>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmProActivityPersonsInvolveAddDto, BcmProActivityPersonsInvolve>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmProActivityPersonsInvolveEditDto, BcmProActivityPersonsInvolve>().ReverseMap();
        }
    }
}
