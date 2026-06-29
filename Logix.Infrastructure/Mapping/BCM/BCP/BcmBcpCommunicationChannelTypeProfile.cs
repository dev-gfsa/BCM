using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpCommunicationChannelTypeProfile : Profile //BcpCommunicationChannelType 
    {
        public BcmBcpCommunicationChannelTypeProfile()
        {
            CreateMap<BcmBcpCommunicationChannelTypeDto, BcmBcpCommunicationChannelType>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpCommunicationChannelTypeAddDto, BcmBcpCommunicationChannelType>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpCommunicationChannelTypeEditDto, BcmBcpCommunicationChannelType>().ReverseMap();
        }
    }
}
