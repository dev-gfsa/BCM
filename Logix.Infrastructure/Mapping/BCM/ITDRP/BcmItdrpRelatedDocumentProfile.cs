using AutoMapper;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Infrastructure.Mapping.BCM.ITDRP
{
    public class BcmItdrpRelatedDocumentProfile : Profile
    {
        public BcmItdrpRelatedDocumentProfile()
        {
            CreateMap<BcmItdrpRelatedDocumentDto, BcmItdrpRelatedDocument>().ReverseMap();
            CreateMap<BcmItdrpRelatedDocumentEditDto, BcmItdrpRelatedDocument>().ReverseMap();
        }
    }
}
