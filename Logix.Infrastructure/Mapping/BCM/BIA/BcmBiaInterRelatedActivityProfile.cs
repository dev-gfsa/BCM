using AutoMapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Infrastructure.Mapping.BCM.BIA
{
    public class BcmBiaInterRelatedActivityProfile : Profile //BiaInterRelatedActivity 
    {
        public BcmBiaInterRelatedActivityProfile()
        {
            CreateMap<BcmBiaInterRelatedActivityDto, BcmBiaInterRelatedActivity>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBiaInterRelatedActivityAddDto, BcmBiaInterRelatedActivity>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaInterRelatedActivityEditDto, BcmBiaInterRelatedActivity>().ReverseMap();
        }
    }
}
