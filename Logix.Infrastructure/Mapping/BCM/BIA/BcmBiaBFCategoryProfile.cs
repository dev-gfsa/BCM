using AutoMapper;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Domain.BCM.BIA;

namespace Logix.Infrastructure.Mapping.BCM.BIA
{
    public class BcmBiaBFCategoryProfile : Profile //BiaBFCategory 
    {
        public BcmBiaBFCategoryProfile()
        {
            CreateMap<BcmBiaBFCategoryDto, BcmBiaBFCategory>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBiaBFCategoryAddDto, BcmBiaBFCategory>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaBFCategoryEditDto, BcmBiaBFCategory>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBiaBFCategoryEditOptionListDto, BcmBiaBFCategory>().ReverseMap();
        }
    }
}
