using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpPlanDocumentProfile : Profile //BcpPlanDocument 
    {
        public BcmBcpPlanDocumentProfile()
        {
            CreateMap<BcmBcpPlanDocumentDto, BcmBcpPlanDocument>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpPlanDocumentAddDto, BcmBcpPlanDocument>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpPlanDocumentEditDto, BcmBcpPlanDocument>().ReverseMap();
        }
    }
}
