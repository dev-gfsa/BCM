using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmPolicyProfile : Profile //Policy 
    {
        public BcmPolicyProfile()
        {
            CreateMap<BcmPolicyDto, BcmPolicy>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmPolicyAddDto, BcmPolicy>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmPolicyEditDto, BcmPolicy>().ReverseMap();
        }
    }
}
