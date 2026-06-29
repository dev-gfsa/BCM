using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpSupportingDocumentProfile : Profile //BcpSupportingDocument 
    {
        public BcmBcpSupportingDocumentProfile()
        {
            CreateMap<BcmBcpSupportingDocumentDto, BcmBcpSupportingDocument>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpSupportingDocumentAddDto, BcmBcpSupportingDocument>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpSupportingDocumentEditDto, BcmBcpSupportingDocument>().ReverseMap();
        }
    }
}
