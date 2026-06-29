using AutoMapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Infrastructure.Mapping.BCM.BIA
{
    public class BcmBiaImpactCriteriaProfile : Profile //BiaImpactCriteria 
    {
        public BcmBiaImpactCriteriaProfile()
        {
            CreateMap<BcmBiaImpactCriteriaDto, BcmBiaImpactCriteria>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBiaImpactCriteriaAddDto, BcmBiaImpactCriteria>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaImpactCriteriaEditDto, BcmBiaImpactCriteria>().ReverseMap();
        }
    }
}
