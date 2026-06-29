using AutoMapper;
using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Infrastructure.Mapping.BCM.CR
{
    public class BcmCrThreatProfile : Profile //BcmCrThreat 
    {
        public BcmCrThreatProfile()
        {
            CreateMap<BcmCrThreatDto, BcmCrThreat>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCrThreatAddDto, BcmCrThreat>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCrThreatEditDto, BcmCrThreat>().ReverseMap();
        }
    }
}
