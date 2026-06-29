using AutoMapper;
using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Infrastructure.Mapping.BCM.FRP

{
    public class BcmFrpRecoveryLocationProfile : Profile //BcmFrpRecoveryLocation 
    {
        public BcmFrpRecoveryLocationProfile()
        {
            CreateMap<BcmFrpRecoveryLocationDto, BcmFrpRecoveryLocation>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmFrpRecoveryLocationDto, BcmFrpRecoveryLocation>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmFrpRecoveryLocationEditDto, BcmFrpRecoveryLocation>().ReverseMap();
        }
    }


}

