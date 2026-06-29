using AutoMapper;
using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Infrastructure.Mapping.BCM.Main
{
    public class BcmLookupDataProfile : Profile //LookupData 
    {
        public BcmLookupDataProfile()
        {
            CreateMap<BcmLookupDataDto, BcmLookupData>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmLookupDataAddDto, BcmLookupData>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmLookupDataEditDto, BcmLookupData>().ReverseMap();
        }
    }
}
