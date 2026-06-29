using AutoMapper;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Domain.BCM.Crises;

namespace Logix.Infrastructure.Mapping.BCM.Crises
{
    public class BcmCmpCommunicationChannelProfile : Profile

    {
        public BcmCmpCommunicationChannelProfile()
        {
            CreateMap<BcmCmpCommunicationChannelDto, BcmCmpCommunicationChannel>().ReverseMap();

            CreateMap<BcmCmpCommunicationChannelAddDto, BcmCmpCommunicationChannel>().ReverseMap();

            CreateMap<BcmCmpCommunicationChannelEditDto, BcmCmpCommunicationChannel>().ReverseMap();


        }

    }


}
