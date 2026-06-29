using AutoMapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Infrastructure.Mapping.BCM.BIA
{
    public class BcmBiaMMRProfile : Profile //BiaMMR 
    {
        public BcmBiaMMRProfile()
        {
            CreateMap<BcmBiaMMRDto, BcmBiaMMR>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBiaMMRAddDto, BcmBiaMMR>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaMMREditDto, BcmBiaMMR>().ReverseMap();
        }
    }
}
