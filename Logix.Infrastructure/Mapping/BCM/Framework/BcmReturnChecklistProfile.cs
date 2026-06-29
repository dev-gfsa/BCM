using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmReturnChecklistProfile : Profile //ReturnChecklist 
    {
        public BcmReturnChecklistProfile()
        {
            CreateMap<BcmReturnChecklistDto, BcmReturnChecklist>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmReturnChecklistAddDto, BcmReturnChecklist>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmReturnChecklistEditDto, BcmReturnChecklist>().ReverseMap();
        }
    }
}
