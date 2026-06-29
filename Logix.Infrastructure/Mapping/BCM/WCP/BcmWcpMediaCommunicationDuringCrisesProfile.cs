using AutoMapper;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Infrastructure.Mapping.BCM.WCP

{
    public class BcmWcpMediaCommunicationDuringCrisesProfile : Profile //BcmWcpMediaCommunicationDuringCrises 
    {
        public BcmWcpMediaCommunicationDuringCrisesProfile()
        {
            CreateMap<BcmWcpMediaCommunicationDuringCrisesDto, BcmWcpMediaCommunicationDuringCrises>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmWcpMediaCommunicationDuringCrisesAddDto, BcmWcpMediaCommunicationDuringCrises>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmWcpMediaCommunicationDuringCrisesEditDto, BcmWcpMediaCommunicationDuringCrises>().ReverseMap();
        }
    }


}

