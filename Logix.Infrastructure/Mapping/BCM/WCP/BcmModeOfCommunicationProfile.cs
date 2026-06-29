using AutoMapper;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Infrastructure.Mapping.BCM.WCP

{
    public class BcmModeOfCommunicationProfile : Profile //BcmModeOfCommunication 
    {
        public BcmModeOfCommunicationProfile()
        {
            CreateMap<BcmModeOfCommunicationDto, BcmModeOfCommunication>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmModeOfCommunicationAddDto, BcmModeOfCommunication>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmModeOfCommunicationEditDto, BcmModeOfCommunication>().ReverseMap();
        }
    }


}

