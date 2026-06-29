using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpRelatedPlanProfile : Profile //BcmBcpRelatedPlan 
    {
        public BcmBcpRelatedPlanProfile()
        {
            CreateMap<BcmBcpRelatedPlanDto, BcmBcpRelatedPlan>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpRelatedPlanEditDto, BcmBcpRelatedPlanDto>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpRelatedPlanEditDto, BcmBcpRelatedPlan>().ReverseMap();
        }
    }
}
