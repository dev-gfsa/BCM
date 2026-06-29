using AutoMapper;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Infrastructure.Mapping.BCM.WCP

{
    public class BcmWcpMediaPressReleaseTypeProfile : Profile //BcmWcpMediaPressReleaseType 
    {
        public BcmWcpMediaPressReleaseTypeProfile()
        {
            CreateMap<BcmWcpMediaPressReleaseTypeDto, BcmWcpMediaPressReleaseType>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmWcpMediaPressReleaseTypeAddDto, BcmWcpMediaPressReleaseType>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmWcpMediaPressReleaseTypeEditDto, BcmWcpMediaPressReleaseType>().ReverseMap();
        }
    }


}

