using AutoMapper;
using Logix.Application.DTOs.BCM.FRP;
using Logix.Domain.BCM.FRP;

namespace Logix.Infrastructure.Mapping.BCM.FRP

{
    public class BcmFrpReuqiredDocumentProfile : Profile //BcmFrpReuqiredDocument 
    {
        public BcmFrpReuqiredDocumentProfile()
        {
            CreateMap<BcmFrpReuqiredDocumentDto, BcmFrpReuqiredDocument>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmFrpReuqiredDocumentDto, BcmFrpReuqiredDocument>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmFrpReuqiredDocumentEditDto, BcmFrpReuqiredDocument>().ReverseMap();
        }
    }

}

