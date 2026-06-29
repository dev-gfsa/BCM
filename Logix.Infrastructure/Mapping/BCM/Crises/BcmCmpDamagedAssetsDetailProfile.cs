using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpDamagedAssetsDetailProfile : Profile

    {
        public BcmCmpDamagedAssetsDetailProfile()
        {
            CreateMap<BcmCmpDamagedAssetsDetailDto, BcmCmpDamagedAssetsDetail>().ReverseMap();

            CreateMap<BcmCmpDamagedAssetsDetailAddDto, BcmCmpDamagedAssetsDetail>().ReverseMap();

            CreateMap<BcmCmpDamagedAssetsDetailEditDto, BcmCmpDamagedAssetsDetail>().ReverseMap();


        }

    }


}
