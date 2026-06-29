using AutoMapper;
using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Infrastructure.Mapping.BCM.FRP

{
    public class BcmFrpRecordsFileProfile : Profile //BcmFrpRecordsFile 
    {
        public BcmFrpRecordsFileProfile()
        {
            CreateMap<BcmFrpRecordsFileDto, BcmFrpRecordsFile>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmFrpRecordsFileDto, BcmFrpRecordsFile>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmFrpRecordsFileEditDto, BcmFrpRecordsFile>().ReverseMap();
        }
    }
}

