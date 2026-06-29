using AutoMapper;
using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Infrastructure.Mapping.BCM.Main
{
    public class BcmAssetEmployeeProfile : Profile //AssetEmployee
    {
        public BcmAssetEmployeeProfile()
        {
            //Mapping Dto To Entity
            CreateMap<BcmAssetEmployeeDto, BcmAssetEmployee>().ReverseMap();

            //Mapping AddDto To Entity
            CreateMap<BcmAssetEmployeeAddDto, BcmAssetEmployee>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmAssetEmployeeEditDto, BcmAssetEmployee>().ReverseMap();
        }
    }
}
