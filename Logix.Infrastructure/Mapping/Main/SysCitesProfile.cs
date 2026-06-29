using AutoMapper;
using Logix.Application.DTOs.Main;
using Logix.Domain.Main;

namespace Logix.Infrastructure.Mapping.Main
{
    public class SysCitesProfile : Profile
    {
        public SysCitesProfile()
        {
            //Mapping CreateDto To Entity
            CreateMap<SysCitesDto, SysCites>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<SysCitesEditDto, SysCites>().ReverseMap();
        }
    }
}
