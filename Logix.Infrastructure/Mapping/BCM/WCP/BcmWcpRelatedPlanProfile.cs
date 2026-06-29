using AutoMapper;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Infrastructure.Mapping.BCM.WCP

{
    public class BcmWcpRelatedPlanProfile : Profile //BcmWcpRelatedPlan 
    {
        public BcmWcpRelatedPlanProfile()
        {
            CreateMap<BcmWcpRelatedPlanDto, BcmWcpRelatedPlan>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmWcpRelatedPlanAddDto, BcmWcpRelatedPlan>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmWcpRelatedPlanEditDto, BcmWcpRelatedPlan>().ReverseMap();
        }
    }


}

