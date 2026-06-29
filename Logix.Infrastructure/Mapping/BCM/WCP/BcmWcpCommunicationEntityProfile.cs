using AutoMapper;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Infrastructure.Mapping.BCM.WCP

{
    public class BcmWcpCommunicationEntityProfile : Profile //BcmWcpCommunicationEntity 

    {
        public BcmWcpCommunicationEntityProfile()
        {
            CreateMap<BcmWcpCommunicationEntityDto, BcmWcpCommunicationEntity>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmWcpCommunicationEntityAddDto, BcmWcpCommunicationEntity>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmWcpCommunicationEntityEditDto, BcmWcpCommunicationEntity>().ReverseMap();
        }
    }


}

