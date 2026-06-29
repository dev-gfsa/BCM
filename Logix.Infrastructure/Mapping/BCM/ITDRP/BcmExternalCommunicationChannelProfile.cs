using AutoMapper;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Infrastructure.Mapping.BCM.ITDRP
{
    public class BcmExternalCommunicationChannelProfile : Profile
    {
        public BcmExternalCommunicationChannelProfile()
        {
            CreateMap<BcmExternalCommunicationChannelDto, BcmExternalCommunicationChannel>().ReverseMap();
            CreateMap<BcmExternalCommunicationChannelEditDto, BcmExternalCommunicationChannel>().ReverseMap();
        }
    }
}
