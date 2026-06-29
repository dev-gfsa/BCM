using AutoMapper;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Infrastructure.Mapping.BCM.WCP

{
    public class BcmWcpSocialMediaCommunicationDuringCrisesProfile : Profile //BcmWcpSocialMediaCommunicationDuringCrises 
    {
        public BcmWcpSocialMediaCommunicationDuringCrisesProfile()
        {
            CreateMap<BcmWcpSocialMediaCommunicationDuringCrisesDto, BcmWcpSocialMediaCommunicationDuringCrises>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmWcpSocialMediaCommunicationDuringCrisesAddDto, BcmWcpSocialMediaCommunicationDuringCrises>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmWcpSocialMediaCommunicationDuringCrisesEditDto, BcmWcpSocialMediaCommunicationDuringCrises>().ReverseMap();
        }
    }


}

