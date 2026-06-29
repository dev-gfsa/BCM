using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;

using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Exercises
{
    public class BcmEtControlActionTeamProfile : Profile

    {
        public BcmEtControlActionTeamProfile()
        {
            CreateMap<BcmEtControlActionTeamDto, BcmEtControlActionTeam>().ReverseMap();

            CreateMap<BcmEtControlActionTeamAddDto, BcmEtControlActionTeam>().ReverseMap();

            CreateMap<BcmEtControlActionTeamEditDto, BcmEtControlActionTeam>().ReverseMap();


        }

    }



}
