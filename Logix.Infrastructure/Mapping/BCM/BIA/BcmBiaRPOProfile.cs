using AutoMapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Infrastructure.Mapping.BCM.BIA
{
    public class BcmBiaRPOProfile : Profile //BiaRPO 
    {
        public BcmBiaRPOProfile()
        {
            CreateMap<BcmBiaRPODto, BcmBiaRPO>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBiaRPOAddDto, BcmBiaRPO>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaRPOEditDto, BcmBiaRPO>().ReverseMap();
        }
    }
}
