using AutoMapper;
using Logix.Application.DTOs.BCM.CDI;
using Logix.Domain.BCM.CDI;

namespace Logix.Infrastructure.Mapping.BCM.CDI
{
    public class BcmCdiActionTakenbyQualityTeamProfile : Profile //BcmCdiActionTakenbyQualityTeam 
    {
        public BcmCdiActionTakenbyQualityTeamProfile()
        {
            CreateMap<BcmCdiActionTakenbyQualityTeamDto, BcmCdiActionTakenbyQualityTeam>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCdiActionTakenbyQualityTeamAddDto, BcmCdiActionTakenbyQualityTeam>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCdiActionTakenbyQualityTeamEditDto, BcmCdiActionTakenbyQualityTeam>().ReverseMap();
        }
    }
}
