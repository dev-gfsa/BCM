using AutoMapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Infrastructure.Mapping.BCM.BIA
{
    public class BcmBiaProcessDependencyProfile : Profile //BiaProcessDependency 
    {
        public BcmBiaProcessDependencyProfile()
        {
            CreateMap<BcmBiaProcessDependencyDto, BcmBiaProcessDependency>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBiaProcessDependencyAddDto, BcmBiaProcessDependency>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaProcessDependencyEditDto, BcmBiaProcessDependency>().ReverseMap();
        }
    }
}
