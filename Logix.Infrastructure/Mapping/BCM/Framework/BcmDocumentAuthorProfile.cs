using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmDocumentAuthorProfile : Profile //DocumentAuthor 
    {
        public BcmDocumentAuthorProfile()
        {
            CreateMap<BcmDocumentAuthorDto, BcmDocumentAuthor>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmDocumentAuthorAddDto, BcmDocumentAuthor>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmDocumentAuthorEditDto, BcmDocumentAuthor>().ReverseMap();
        }
    }
}
