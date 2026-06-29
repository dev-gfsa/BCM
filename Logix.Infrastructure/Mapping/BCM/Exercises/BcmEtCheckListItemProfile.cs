using AutoMapper;
using Logix.Application.DTOs.BCM.Exercises;

using Logix.Domain.BCM.Exercises;

namespace Logix.Infrastructure.Mapping.BCM.Exercises
{
    public class BcmEtCheckListItemProfile : Profile

    {
        public BcmEtCheckListItemProfile()
        {
            CreateMap<BcmEtCheckListItemDto, BcmEtCheckListItem>().ReverseMap();

            CreateMap<BcmEtCheckListItemAddDto, BcmEtCheckListItem>().ReverseMap();

            CreateMap<BcmEtCheckListItemEditDto, BcmEtCheckListItem>().ReverseMap();


        }

    }



}
