using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmPolicyObjectiveProfile : Profile //PolicyObjective 
    {
        public BcmPolicyObjectiveProfile()
        {
            CreateMap<BcmPolicyObjectiveDto, BcmPolicyObjective>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmPolicyObjectiveAddDto, BcmPolicyObjective>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmPolicyObjectiveEditDto, BcmPolicyObjective>().ReverseMap();
        }
    }
}
