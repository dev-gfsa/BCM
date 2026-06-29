using AutoMapper;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Infrastructure.Mapping.BCM.FRP

{
    public class BcmItdrpPlanRelatedCriseEventProfile : Profile //BcmFrpRecordsFile 
    {
        public BcmItdrpPlanRelatedCriseEventProfile()
        {
            CreateMap<BcmItdrpPlanRelatedCriseEventDto, BcmItdrpPlanRelatedCriseEvent>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmItdrpPlanRelatedCriseEventAddDto, BcmItdrpPlanRelatedCriseEvent>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmItdrpPlanRelatedCriseEventEditDto, BcmItdrpPlanRelatedCriseEvent>().ReverseMap();
        }
    }
}

