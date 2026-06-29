using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpCommunicationChannelsModeProfile : Profile //BcpCommunicationChannelType 
    {
        public BcmBcpCommunicationChannelsModeProfile()
        {
            CreateMap<BcmBcpCommunicationChannelsModeDto, BcmBcpCommunicationChannelsMode>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpCommunicationChannelsModeEditDto, BcmBcpCommunicationChannelsMode>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpCommunicationChannelsModeEditDto, BcmBcpCommunicationChannelsModeDto>().ReverseMap();
        }
    }
}
