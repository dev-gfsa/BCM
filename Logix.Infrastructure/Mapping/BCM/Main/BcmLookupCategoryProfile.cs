using AutoMapper;
using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Infrastructure.Mapping.BCM.Main
{
    public class BcmLookupCategoryProfile : Profile //LookupCategory 
    {
        public BcmLookupCategoryProfile()
        {
            CreateMap<BcmLookupCategoryDto, BcmLookupCategory>().ReverseMap();

        }
    }
}
