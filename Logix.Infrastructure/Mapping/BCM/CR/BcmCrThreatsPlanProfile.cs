using AutoMapper;
using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Infrastructure.Mapping.BCM.CR
{
    public class BcmCrThreatsPlanProfile : Profile //BcmCrThreatsPlan 
    {
        public BcmCrThreatsPlanProfile()
        {
            CreateMap<BcmCrThreatsPlanDto, BcmCrThreatsPlan>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCrThreatsPlanAddDto, BcmCrThreatsPlan>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCrThreatsPlanEditDto, BcmCrThreatsPlan>().ReverseMap();
        }
    }
}
