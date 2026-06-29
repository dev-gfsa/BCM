using AutoMapper;
using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Infrastructure.Mapping.BCM.CR
{
    public class BcmCrImpactsLookUpProfile : Profile //BcmCrThreat 
    {
        public BcmCrImpactsLookUpProfile()
        {
            CreateMap<BcmCrImpactsLookUpDto, BcmCrImpactsLookUp>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCrImpactsLookUpAddDto, BcmCrImpactsLookUp>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCrImpactsLookUpEditDto, BcmCrImpactsLookUp>().ReverseMap();
        }
    }
}
