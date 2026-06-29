using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpSetupCommandCenterProfile : Profile

    {
        public BcmCmpSetupCommandCenterProfile()
        {
            CreateMap<BcmCmpSetupCommandCenterDto, BcmCmpSetupCommandCenter>().ReverseMap();

            CreateMap<BcmCmpSetupCommandCenterAddDto, BcmCmpSetupCommandCenter>().ReverseMap();

            CreateMap<BcmCmpSetupCommandCenterEditDto, BcmCmpSetupCommandCenter>().ReverseMap();


        }

    }


}
