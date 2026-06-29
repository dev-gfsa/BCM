using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpTargetAudianceTypeProfile : Profile

    {
        public BcmCmpTargetAudianceTypeProfile()
        {
            CreateMap<BcmCmpTargetAudianceTypeDto, BcmCmpTargetAudianceType>().ReverseMap();

            CreateMap<BcmCmpTargetAudianceTypeAddDto, BcmCmpTargetAudianceType>().ReverseMap();

            CreateMap<BcmCmpTargetAudianceTypeEditDto, BcmCmpTargetAudianceType>().ReverseMap();


        }

    }


}
