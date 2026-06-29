using AutoMapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Infrastructure.Mapping.BCM.BIA
{
    public class BcmBiaReferenceProfile : Profile //BiaReference 
    {
        public BcmBiaReferenceProfile()
        {
            CreateMap<BcmBiaReferenceDto, BcmBiaReference>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBiaReferenceAddDto, BcmBiaReference>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaReferenceEditDto, BcmBiaReference>().ReverseMap();
        }
    }
}
