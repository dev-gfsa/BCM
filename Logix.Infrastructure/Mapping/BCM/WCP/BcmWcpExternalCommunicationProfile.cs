using AutoMapper;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Infrastructure.Mapping.BCM.WCP

{
    public class BcmWcpExternalCommunicationProfile : Profile //BcmWcpExternalCommunication 
    {
        public BcmWcpExternalCommunicationProfile()
        {
            CreateMap<BcmWcpExternalCommunicationDto, BcmWcpExternalCommunication>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmWcpExternalCommunicationAddDto, BcmWcpExternalCommunication>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmWcpExternalCommunicationEditDto, BcmWcpExternalCommunication>().ReverseMap();
        }
    }


}

