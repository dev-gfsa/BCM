using AutoMapper;
using Logix.Application.DTOs.BCM.CDI;
using Logix.Domain.BCM.CDI;

namespace Logix.Infrastructure.Mapping.BCM.CDI
{
    public class BcmCdiMasterListDocumentProfile : Profile //BcmCdiMasterListDocument 
    {
        public BcmCdiMasterListDocumentProfile()
        {
            CreateMap<BcmCdiMasterListDocumentDto, BcmCdiMasterListDocument>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmCdiMasterListDocumentAddDto, BcmCdiMasterListDocument>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmCdiMasterListDocumentEditDto, BcmCdiMasterListDocument>().ReverseMap();
        }
    }
}
