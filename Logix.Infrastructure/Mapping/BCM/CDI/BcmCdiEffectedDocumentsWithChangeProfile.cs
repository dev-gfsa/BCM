using AutoMapper;
using Logix.Application.DTOs.BCM.CDI;
using Logix.Domain.BCM.CDI;

namespace Logix.Infrastructure.Mapping.BCM.CDI
{
    public class BcmCdiEffectedDocumentsWithChangeProfile : Profile //BcmCdiEffectedDocumentsWithChange 
    {
        public BcmCdiEffectedDocumentsWithChangeProfile()
        {
            CreateMap<BcmCdiEffectedDocumentsWithChangeDto, BcmCdiEffectedDocumentsWithChange>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCdiEffectedDocumentsWithChangeAddDto, BcmCdiEffectedDocumentsWithChange>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCdiEffectedDocumentsWithChangeEditDto, BcmCdiEffectedDocumentsWithChange>().ReverseMap();
        }
    }
}
