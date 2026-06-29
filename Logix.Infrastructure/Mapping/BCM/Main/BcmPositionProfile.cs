using AutoMapper;
using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Infrastructure.Mapping.BCM.Main
{
    public class BcmPositionProfile : Profile //Position 
    {
        public BcmPositionProfile()
        {
            CreateMap<BcmPositionDto, BcmPosition>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmPositionAddDto, BcmPosition>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmPositionEditDto, BcmPosition>().ReverseMap();
        }
    }
}
