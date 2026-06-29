using AutoMapper;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Infrastructure.Mapping.BCM.WCP

{
    public class BcmWcpCommunicationStructureProfile : Profile //BcmWcpCommunicationStructure 
    {
        public BcmWcpCommunicationStructureProfile()
        {
            CreateMap<BcmWcpCommunicationStructureDto, BcmWcpCommunicationStructure>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmWcpCommunicationStructureAddDto, BcmWcpCommunicationStructure>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmWcpCommunicationStructureEditDto, BcmWcpCommunicationStructure>().ReverseMap();
        }
    }


}

