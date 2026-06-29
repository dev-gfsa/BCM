using AutoMapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Infrastructure.Mapping.BCM.BIA
{
    public class BcmBiaOtherDependencyProfile : Profile //BiaOtherDependency 
    {
        public BcmBiaOtherDependencyProfile()
        {
            CreateMap<BcmBiaOtherDependencyDto, BcmBiaOtherDependency>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBiaOtherDependencyAddDto, BcmBiaOtherDependency>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaOtherDependencyEditDto, BcmBiaOtherDependency>().ReverseMap();
        }
    }
}
