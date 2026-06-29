using AutoMapper;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Infrastructure.Mapping.BCM.WCP

{
    public class BcmWcpCommMapsFactProfile : Profile //BcmWcpCommMapsFact 
    {
        public BcmWcpCommMapsFactProfile()
        {
            CreateMap<BcmWcpCommMapsFactDto, BcmWcpCommMapsFact>().ReverseMap();
            //Mapping CreateDto To Entity
            CreateMap<BcmWcpCommMapsFactAddDto, BcmWcpCommMapsFact>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmWcpCommMapsFactEditDto, BcmWcpCommMapsFact>().ReverseMap();
        }
    }


}

