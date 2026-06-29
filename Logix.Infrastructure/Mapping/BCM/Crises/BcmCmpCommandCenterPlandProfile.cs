using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpCommandCenterPlandProfile : Profile

    {
        public BcmCmpCommandCenterPlandProfile()
        {
            CreateMap<BcmCmpCommandCenterPlandAddDto, BcmCmpCommandCenterPland>().ReverseMap();

            CreateMap<BcmCmpCommandCenterPlandEditDto, BcmCmpCommandCenterPland>().ReverseMap();

            CreateMap<BcmCmpCommandCenterPlandDto, BcmCmpCommandCenterPland>().ReverseMap();


        }

    }


}
