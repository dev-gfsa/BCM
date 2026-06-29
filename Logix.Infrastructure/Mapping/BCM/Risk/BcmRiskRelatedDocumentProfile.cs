using AutoMapper;
using Logix.Application.DTOs.BCM.Risk;
using Logix.Domain.BCM.Risk;

namespace Logix.Infrastructure.Mapping.BCM.Risk
{
    public class BcmRiskRelatedDocumentProfile : Profile
    {
        public BcmRiskRelatedDocumentProfile()
        {
            CreateMap<BcmRiskRelatedDocumentDto, BcmRiskRelatedDocument>().ReverseMap();
            CreateMap<BcmRiskRelatedDocumentEditDto, BcmRiskRelatedDocument>().ReverseMap();
            CreateMap<BcmRiskRelatedDocumentEditDto, BcmRiskRelatedDocumentDto>().ReverseMap();
        }
    }
}
