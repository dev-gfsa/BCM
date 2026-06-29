using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;

using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Exercises
{
    public class BcmEtRolePlayOutTeamProfile : Profile

    {
        public BcmEtRolePlayOutTeamProfile()
        {
            CreateMap<BcmEtRolePlayOutTeamDto, BcmEtRolePlayOutTeam>().ReverseMap();

            CreateMap<BcmEtRolePlayOutTeamAddDto, BcmEtRolePlayOutTeam>().ReverseMap();

            CreateMap<BcmEtRolePlayOutTeamEditDto, BcmEtRolePlayOutTeam>().ReverseMap();


        }

    }



}
