using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpCommunicationplanProfile : Profile //BcpPlanAuthor 
    {
        public BcmBcpCommunicationplanProfile()
        {
            CreateMap<BcmBcpCommunicationplanDto, BcmBcpCommunicationplan>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpCommunicationplanEditDto, BcmBcpCommunicationplanDto>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpCommunicationplanEditDto, BcmBcpCommunicationplan>().ReverseMap();
        }
    }
}
