using AutoMapper;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Infrastructure.Mapping.BCM.WCP

{
    public class BcmWcpCommMapsSubFactProfile : Profile //BcmWcpCommMapsSubFact 
    {
        public BcmWcpCommMapsSubFactProfile()

        {
            CreateMap<BcmWcpCommMapsSubFactDto, BcmWcpCommMapsSubFact>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmWcpCommMapsSubFactAddDto, BcmWcpCommMapsSubFact>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmWcpCommMapsSubFactEditDto, BcmWcpCommMapsSubFact>().ReverseMap();
        }
    }


}

