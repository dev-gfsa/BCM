using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmTeamPositionProfile : Profile //TeamPosition 
    {
        public BcmTeamPositionProfile()
        {
            CreateMap<BcmTeamPositionDto, BcmTeamPosition>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmTeamPositionAddDto, BcmTeamPosition>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmTeamPositionEditDto, BcmTeamPosition>().ReverseMap();
        }
    }
}
