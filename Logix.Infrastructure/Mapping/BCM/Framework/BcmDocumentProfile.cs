using AutoMapper;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Domain.BCM.Framework;

namespace Logix.Infrastructure.Mapping.BCM.Framework
{
    public class BcmDocumentProfile : Profile //Document 
    {
        public BcmDocumentProfile()
        {
            CreateMap<BcmDocumentDto, BcmDocument>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmDocumentAddDto, BcmDocument>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmDocumentEditDto, BcmDocument>().ReverseMap();
        }
    }
}
