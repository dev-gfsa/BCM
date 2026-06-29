using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmTeamProfile : Profile //Team 
    {
        public BcmTeamProfile()
        {
            CreateMap<BcmTeamDto, BcmTeam>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmTeamAddDto, BcmTeam>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmTeamEditDto, BcmTeam>().ReverseMap();
        }
    }
}
