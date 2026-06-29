using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmPolicyRequirementProfile : Profile //PolicyRequirement 
    {
        public BcmPolicyRequirementProfile()
        {
            CreateMap<BcmPolicyRequirementDto, BcmPolicyRequirement>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmPolicyRequirementAddDto, BcmPolicyRequirement>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmPolicyRequirementEditDto, BcmPolicyRequirement>().ReverseMap();
        }
    }
}
