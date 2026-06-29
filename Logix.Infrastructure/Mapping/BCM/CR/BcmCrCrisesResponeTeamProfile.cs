using AutoMapper;
using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Infrastructure.Mapping.BCM.CR
{
    public class BcmCrCrisesResponseTeamProfile : Profile //BcmCrCrisesResponseTeam 
    {
        public BcmCrCrisesResponseTeamProfile()
        {
            CreateMap<BcmCrCrisesResponseTeamDto, BcmCrCrisesResponseTeam>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCrCrisesResponseTeamAddDto, BcmCrCrisesResponseTeam>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCrCrisesResponseTeamEditDto, BcmCrCrisesResponseTeam>().ReverseMap();
        }
    }
}
