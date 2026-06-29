using AutoMapper;
using Logix.Application.DTOs.BCM.CDI;
using Logix.Domain.BCM.CDI;

namespace Logix.Infrastructure.Mapping.BCM.CDI
{
    public class BcmCdiDocumentChangeRequestProfile : Profile //BcmCdiDocumentChangeRequest 
    {
        public BcmCdiDocumentChangeRequestProfile()
        {
            CreateMap<BcmCdiDocumentChangeRequestDto, BcmCdiDocumentChangeRequest>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCdiDocumentChangeRequestAddDto, BcmCdiDocumentChangeRequest>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCdiDocumentChangeRequestEditDto, BcmCdiDocumentChangeRequest>().ReverseMap();
        }
    }
}
