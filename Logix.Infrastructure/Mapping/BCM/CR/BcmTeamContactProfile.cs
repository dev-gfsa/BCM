
using AutoMapper;
using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Infrastructure.Mapping.BCM.CR
{
    public class BcmTeamContactProfile : Profile //BcmTeamContact 
    {
        public BcmTeamContactProfile()
        {
            CreateMap<BcmTeamContactDto, BcmTeamContact>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmTeamContactAddDto, BcmTeamContact>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmTeamContactEditDto, BcmTeamContact>().ReverseMap();
        }
    }
}
