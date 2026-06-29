using AutoMapper;
using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Infrastructure.Mapping.BCM.FRP

{
    public class BcmFrpFunctionProcessProfile : Profile //BcmFrpFunctionProcess 
    {
        public BcmFrpFunctionProcessProfile()
        {
            CreateMap<BcmFrpFunctionProcessDto, BcmFrpFunctionProcess>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmFrpFunctionProcessAddDto, BcmFrpFunctionProcess>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmFrpFunctionProcessEditDto, BcmFrpFunctionProcess>().ReverseMap();
        }
    }
}

