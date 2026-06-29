using AutoMapper;
using Logix.Application.DTOs.BCM.WCP;
using Logix.Domain.BCM.WCP;

namespace Logix.Infrastructure.Mapping.BCM.WCP

{
    public class BcmWcpRelatedDocuementProfile : Profile //BcmWcpRelatedDocuement 
    {
        public BcmWcpRelatedDocuementProfile()
        {
            CreateMap<BcmWcpRelatedDocuementDto, BcmWcpRelatedDocuement>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmWcpRelatedDocuementAddDto, BcmWcpRelatedDocuement>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmWcpRelatedDocuementEditDto, BcmWcpRelatedDocuement>().ReverseMap();
        }
    }


}

