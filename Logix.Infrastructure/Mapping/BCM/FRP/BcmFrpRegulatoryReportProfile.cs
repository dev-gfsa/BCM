using AutoMapper;
using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Infrastructure.Mapping.BCM.FRP

{
    public class BcmFrpRegulatoryReportProfile : Profile //BcmFrpRegulatoryReport 
    {
        public BcmFrpRegulatoryReportProfile()
        {
            CreateMap<BcmFrpRegulatoryReportDto, BcmFrpRegulatoryReport>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmFrpRegulatoryReportDto, BcmFrpRegulatoryReport>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmFrpRegulatoryReportEditDto, BcmFrpRegulatoryReport>().ReverseMap();
        }
    }


}

