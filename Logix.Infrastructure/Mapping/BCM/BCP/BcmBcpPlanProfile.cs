using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpPlanProfile : Profile //BcpPlan 
    {
        public BcmBcpPlanProfile()
        {
            CreateMap<BcmBcpPlanDto, BcmBcpPlan>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpPlanAddDto, BcmBcpPlan>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpPlanEditDto, BcmBcpPlan>().ReverseMap();
        }
    }
}
