using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpPlanLocationProfile : Profile //BcpPlanLocation 
    {
        public BcmBcpPlanLocationProfile()
        {
            CreateMap<BcmBcpPlanLocationDto, BcmBcpPlanLocation>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpPlanLocationAddDto, BcmBcpPlanLocation>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpPlanLocationEditDto, BcmBcpPlanLocation>().ReverseMap();
        }
    }
}
