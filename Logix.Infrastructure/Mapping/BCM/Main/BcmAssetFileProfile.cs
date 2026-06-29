using AutoMapper;
using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Infrastructure.Mapping.BCM.Main
{
    public class BcmAssetFileProfile : Profile //AssetFile
    {
        public BcmAssetFileProfile()
        {
            //Mapping Dto To Entity
            CreateMap<BcmAssetFileDto, BcmAssetFile>().ReverseMap();

            //Mapping AddDto To Entity
            CreateMap<BcmAssetFileAddDto, BcmAssetFile>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmAssetFileEditDto, BcmAssetFile>().ReverseMap();
        }
    }
}
