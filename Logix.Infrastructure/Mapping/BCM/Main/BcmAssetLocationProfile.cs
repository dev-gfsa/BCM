using AutoMapper;
using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Infrastructure.Mapping.BCM.Main
{
    public class BcmAssetLocationProfile : Profile //AssetLocation
    {
        public BcmAssetLocationProfile()
        {
            //Mapping Dto To Entity
            CreateMap<BcmAssetLocationDto, BcmAssetLocation>().ReverseMap();

            //Mapping AddDto To Entity
            CreateMap<BcmAssetLocationAddDto, BcmAssetLocation>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmAssetLocationEditDto, BcmAssetLocation>().ReverseMap();
        }
    }
}
