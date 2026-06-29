using AutoMapper;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpAssetTypeProfile : Profile

    {
        public BcmCmpAssetTypeProfile()
        {
            CreateMap<BcmCmpAssetTypeDto, BcmCmpAssetType>().ReverseMap();
            CreateMap<BcmCmpAssetTypeAddDto, BcmCmpAssetType>().ReverseMap();
            CreateMap<BcmCmpAssetTypeEditDto, BcmCmpAssetType>().ReverseMap();


        }

    }


}
