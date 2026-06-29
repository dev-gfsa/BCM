using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpRecoveryActivityProfile : Profile //BcpRecoveryActivity 
    {
        public BcmBcpRecoveryActivityProfile()
        {
            CreateMap<BcmBcpRecoveryActivityDto, BcmBcpRecoveryActivity>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpRecoveryActivityAddDto, BcmBcpRecoveryActivity>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpRecoveryActivityEditDto, BcmBcpRecoveryActivity>().ReverseMap();
        }
    }
}
