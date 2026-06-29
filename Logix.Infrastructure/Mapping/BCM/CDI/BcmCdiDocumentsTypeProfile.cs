using AutoMapper;
using Logix.Application.DTOs.BCM.CDI;
using Logix.Domain.BCM.CDI;

namespace Logix.Infrastructure.Mapping.BCM.CDI
{
    public class BcmCdiDocumentsTypeProfile : Profile //BcmCdiDocumentsType 
    {
        public BcmCdiDocumentsTypeProfile()
        {
            CreateMap<BcmCdiDocumentsTypeDto, BcmCdiDocumentsType>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCdiDocumentsTypeAddDto, BcmCdiDocumentsType>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCdiDocumentsTypeEditDto, BcmCdiDocumentsType>().ReverseMap();
        }
    }
}
