using AutoMapper;
using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Infrastructure.Mapping.BCM.FRP

{
    public class BcmFrpRelatedFunctionProfile : Profile //BcmFrpRelatedFunction 
    {
        public BcmFrpRelatedFunctionProfile()
        {
            CreateMap<BcmFrpRelatedFunctionDto, BcmFrpRelatedFunction>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmFrpRelatedFunctionAddDto, BcmFrpRelatedFunction>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmFrpRelatedFunctionEditDto, BcmFrpRelatedFunction>().ReverseMap();
        }
    }
}

