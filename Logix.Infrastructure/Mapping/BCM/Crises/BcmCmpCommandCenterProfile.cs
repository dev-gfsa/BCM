using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpCommandCenterProfile : Profile

    {
        public BcmCmpCommandCenterProfile()
        {
            CreateMap<BcmCmpCommandCenterDto, BcmCmpCommandCenter>().ReverseMap();

            CreateMap<BcmCmpCommandCenterAddDto, BcmCmpCommandCenter>().ReverseMap();

            CreateMap<BcmCmpCommandCenterEditDto, BcmCmpCommandCenter>().ReverseMap();


        }

    }


}
