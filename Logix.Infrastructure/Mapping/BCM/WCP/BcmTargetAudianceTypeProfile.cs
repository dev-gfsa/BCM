using AutoMapper;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Infrastructure.Mapping.BCM.WCP

{
    public class BcmTargetAudianceTypeProfile : Profile //BcmTargetAudianceType 
    {
        public BcmTargetAudianceTypeProfile()
        {
            CreateMap<BcmTargetAudianceTypeDto, BcmTargetAudianceType>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmTargetAudianceTypeAddDto, BcmTargetAudianceType>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmTargetAudianceTypeEditDto, BcmTargetAudianceType>().ReverseMap();
        }
    }


}

