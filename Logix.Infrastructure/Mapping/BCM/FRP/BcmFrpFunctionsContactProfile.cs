using AutoMapper;
using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Infrastructure.Mapping.BCM.FRP

{
    public class BcmFrpFunctionsContactProfile : Profile //BcmFrpInternalDependency 
    {
        public BcmFrpFunctionsContactProfile()
        {
            CreateMap<BcmFrpFunctionsContactDto, BcmFrpFunctionsContact>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmFrpFunctionsContactDto, BcmFrpFunctionsContact>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmFrpFunctionsContactEditDto, BcmFrpFunctionsContactDto>().ReverseMap();
        }
    }
}

