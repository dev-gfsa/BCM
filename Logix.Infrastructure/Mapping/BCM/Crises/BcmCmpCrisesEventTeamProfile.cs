using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpCrisesEventTeamProfile : Profile

    {
        public BcmCmpCrisesEventTeamProfile()
        {
            CreateMap<BcmCmpCrisesEventTeamAddDto, BcmCmpCrisesEventTeam>().ReverseMap();

            CreateMap<BcmCmpCrisesEventTeamEditDto, BcmCmpCrisesEventTeam>().ReverseMap();

            CreateMap<BcmCmpCrisesEventTeamDto, BcmCmpCrisesEventTeam>().ReverseMap();


        }

    }


}
