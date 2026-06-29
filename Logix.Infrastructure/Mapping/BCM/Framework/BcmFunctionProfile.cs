using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmFunctionProfile : Profile //Function 
    {
        public BcmFunctionProfile()
        {
            CreateMap<BcmFunctionDto, BcmFunction>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmFunctionAddDto, BcmFunction>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmFunctionEditDto, BcmFunction>().ReverseMap();
        }
    }
}
