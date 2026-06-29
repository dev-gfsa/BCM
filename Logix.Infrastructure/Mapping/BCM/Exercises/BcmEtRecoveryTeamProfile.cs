using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;

using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Exercises
{
    public class BcmEtRecoveryTeamProfile : Profile

    {
        public BcmEtRecoveryTeamProfile()
        {
            CreateMap<BcmEtRecoveryTeamDto, BcmEtRecoveryTeam>().ReverseMap();

            CreateMap<BcmEtRecoveryTeamAddDto, BcmEtRecoveryTeam>().ReverseMap();

            CreateMap<BcmEtRecoveryTeamEditDto, BcmEtRecoveryTeam>().ReverseMap();


        }

    }



}
