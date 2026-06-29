using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpRecoveryActivityPlanProfile : Profile //BcpRecoveryActivityPlan 
    {
        public BcmBcpRecoveryActivityPlanProfile()
        {
            CreateMap<BcmBcpRecoveryActivityPlanDto, BcmBcpRecoveryActivityPlan>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpRecoveryActivityPlanAddDto, BcmBcpRecoveryActivityPlan>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpRecoveryActivityPlanEditDto, BcmBcpRecoveryActivityPlan>().ReverseMap();
        }
    }
}
