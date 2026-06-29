using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpPlanTeamProfile : Profile

    {
        public BcmCmpPlanTeamProfile()
        {
            CreateMap<BcmCmpPlanTeamDto, BcmCmpPlanTeam>().ReverseMap();

            CreateMap<BcmCmpPlanTeamAddDto, BcmCmpPlanTeam>().ReverseMap();

            CreateMap<BcmCmpPlanTeamEditDto, BcmCmpPlanTeam>().ReverseMap();


        }

    }


}
