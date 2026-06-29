using AutoMapper;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Infrastructure.Mapping.BCM.WCP

{
    public class BcmWcpCommunicationMapProfile : Profile //BcmWcpCommunicationMap 
    {
        public BcmWcpCommunicationMapProfile()
        {
            CreateMap<BcmWcpCommunicationMapDto, BcmWcpCommunicationMap>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmWcpCommunicationMapAddDto, BcmWcpCommunicationMap>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmWcpCommunicationMapEditDto, BcmWcpCommunicationMap>().ReverseMap();
        }
    }


}

