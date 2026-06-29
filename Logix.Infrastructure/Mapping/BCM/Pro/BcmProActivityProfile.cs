using AutoMapper;
using Logix.Application.DTOs.BCM.Pro;
using Logix.Domain.BCM.Pro;

namespace Logix.Infrastructure.Mapping.BCM.Pro
{
    public class BcmProActivityProfile : Profile //Activity 
    {
        public BcmProActivityProfile()
        {
            CreateMap<BcmProActivityDto, BcmProActivity>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmProActivityAddDto, BcmProActivity>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmProActivityEditDto, BcmProActivity>().ReverseMap();
        }
    }
}
