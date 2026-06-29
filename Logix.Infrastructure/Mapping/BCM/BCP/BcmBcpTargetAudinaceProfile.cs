using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpTargetAudinaceProfile : Profile //BcpPlanAuthor 
    {
        public BcmBcpTargetAudinaceProfile()
        {
            CreateMap<BcmBcpTargetAudinaceDto, BcmBcpTargetAudinace>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpTargetAudinaceEditDto, BcmBcpTargetAudinaceDto>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpTargetAudinaceEditDto, BcmBcpTargetAudinace>().ReverseMap();
        }
    }
}
