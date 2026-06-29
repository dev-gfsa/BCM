using AutoMapper;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Infrastructure.Mapping.BCM.WCP

{
    public class BcmWcpWcplanProfile : Profile //BcmWcpWcplan 
    {
        public BcmWcpWcplanProfile()
        {
            CreateMap<BcmWcpWcplanDto, BcmWcpWcplan>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmWcpWcplanAddDto, BcmWcpWcplan>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmWcpWcplanEditDto, BcmWcpWcplan>().ReverseMap();
        }
    }


}

