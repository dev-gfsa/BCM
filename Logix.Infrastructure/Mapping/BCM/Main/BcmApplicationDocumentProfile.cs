using AutoMapper;
using Logix.Application.DTOs.BCM.Main;
using Logix.Domain.BCM.Main;

namespace Logix.Infrastructure.Mapping.BCM.Main
{
    public class BcmApplicationDocumentProfile : Profile //ApplicationDocument
    {
        public BcmApplicationDocumentProfile()
        {
            //Mapping Dto To Entity
            CreateMap<BcmApplicationDocumentDto, BcmApplicationDocument>().ReverseMap();

            //Mapping AddDto To Entity
            CreateMap<BcmApplicationDocumentAddDto, BcmApplicationDocument>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmApplicationDocumentEditDto, BcmApplicationDocument>().ReverseMap();
        }
    }
}
