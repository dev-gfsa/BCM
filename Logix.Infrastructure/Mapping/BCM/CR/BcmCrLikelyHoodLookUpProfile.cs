using AutoMapper;
using Logix.Application.DTOs.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Infrastructure.Mapping.BCM.CR
{
    public class BcmCrLikelyHoodLookUpProfile : Profile //BcmCrLikelyHoodLookUp 
    {
        public BcmCrLikelyHoodLookUpProfile()
        {
            CreateMap<BcmCrLikelyHoodLookUpDto, BcmCrLikelyHoodLookUp>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCrLikelyHoodLookUpAddDto, BcmCrLikelyHoodLookUp>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCrLikelyHoodLookUpEditDto, BcmCrLikelyHoodLookUp>().ReverseMap();
        }
    }
}
