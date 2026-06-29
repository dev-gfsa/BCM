using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpPlanCommunicationChannelProfile : Profile //BcpPlanCommunicationChannel 
    {
        public BcmBcpPlanCommunicationChannelProfile()
        {
            CreateMap<BcmBcpPlanCommunicationChannelDto, BcmBcpPlanCommunicationChannel>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpPlanCommunicationChannelAddDto, BcmBcpPlanCommunicationChannel>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpPlanCommunicationChannelEditDto, BcmBcpPlanCommunicationChannel>().ReverseMap();
        }
    }
}
