using AutoMapper;
using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Infrastructure.Mapping.BCM.CR
{
    public class BcmTeamTypeProfile : Profile //BcmTeamType 
    {
        public BcmTeamTypeProfile()
        {
            CreateMap<BcmTeamTypeDto, BcmTeamType>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmTeamTypeAddDto, BcmTeamType>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmTeamTypeEditDto, BcmTeamType>().ReverseMap();
        }
    }
}
