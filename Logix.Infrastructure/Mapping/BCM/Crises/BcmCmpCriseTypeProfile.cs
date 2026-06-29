using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpCriseTypeProfile : Profile

    {
        public BcmCmpCriseTypeProfile()
        {
            CreateMap<BcmCmpCriseTypeDto, BcmCmpCriseType>().ReverseMap();

            CreateMap<BcmCmpCriseTypeEditDto, BcmCmpCriseType>().ReverseMap();

            CreateMap<BcmCmpCriseTypeAddDto, BcmCmpCriseType>().ReverseMap();


        }

    }


}
