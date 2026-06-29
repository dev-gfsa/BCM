using AutoMapper;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Infrastructure.Mapping.BCM.WCP

{
    public class BcmWcpRecordsDocProfile : Profile //BcmWcpRecordsDoc 
    {
        public BcmWcpRecordsDocProfile()
        {
            CreateMap<BcmWcpRecordsDocDto, BcmWcpRecordsDoc>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmWcpRecordsDocAddDto, BcmWcpRecordsDoc>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmWcpRecordsDocEditDto, BcmWcpRecordsDoc>().ReverseMap();
        }
    }


}

