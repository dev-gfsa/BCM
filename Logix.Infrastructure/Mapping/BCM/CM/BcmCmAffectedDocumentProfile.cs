using AutoMapper;
using Logix.Application.DTOs.BCM.CM;
using Logix.Domain.BCM.CM;

namespace Logix.Infrastructure.Mapping.BCM.CM
{
    public class BcmCmAffectedDocumentProfile : Profile
    {
        public BcmCmAffectedDocumentProfile()
        {
            CreateMap<BcmCmAffectedDocumentDto, BcmCmAffectedDocument>().ReverseMap();
            CreateMap<AffectedDocumentAddDto, BcmCmAffectedDocument>().ReverseMap();
            CreateMap<BcmCmAffectedDocumentAddDto, BcmCmAffectedDocument>().ReverseMap();
            CreateMap<BcmCmAffectedDocumentEditDto, BcmCmAffectedDocument>().ReverseMap();
        }
    }
}
