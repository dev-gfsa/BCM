using AutoMapper;
using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Infrastructure.Mapping.BCM.Main
{
    public class BcmAssetProfile : Profile //BcmAsset 
    {
        public BcmAssetProfile()
        {
            //Mapping Dto To Entity
            CreateMap<BcmAssetDto, BcmAsset>().ReverseMap();

            //Mapping AddDto To Entity
            CreateMap<BcmAssetAddDto, BcmAsset>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmAssetEditDto, BcmAsset>().ReverseMap();
        }
    }
}
