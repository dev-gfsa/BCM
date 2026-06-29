using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpRecoveryActivityStepProfile : Profile //BcpRecoveryActivityStep 
    {
        public BcmBcpRecoveryActivityStepProfile()
        {
            CreateMap<BcmBcpRecoveryActivityStepDto, BcmBcpRecoveryActivityStep>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpRecoveryActivityStepAddDto, BcmBcpRecoveryActivityStep>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpRecoveryActivityStepEditDto, BcmBcpRecoveryActivityStep>().ReverseMap();
        }
    }
}
