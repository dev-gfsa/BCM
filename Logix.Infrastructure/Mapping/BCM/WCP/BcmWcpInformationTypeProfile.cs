using AutoMapper;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Infrastructure.Mapping.BCM.WCP

{
    public class BcmWcpInformationTypeProfile : Profile //BcmWcpInformationType 
    {
        public BcmWcpInformationTypeProfile()
        {
            CreateMap<BcmWcpInformationTypeDto, BcmWcpInformationType>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmWcpInformationTypeAddDto, BcmWcpInformationType>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmWcpInformationTypeEditDto, BcmWcpInformationType>().ReverseMap();
        }
    }


}

