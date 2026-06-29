using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpRelatedExcersiseProfile : Profile //BcpPlanAuthor 
    {
        public BcmBcpRelatedExcersiseProfile()
        {
            CreateMap<BcmBcpRelatedExcersiseDto, BcmBcpRelatedExcersise>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpRelatedExcersiseEditDto, BcmBcpRelatedExcersiseDto>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpRelatedExcersiseEditDto, BcmBcpRelatedExcersise>().ReverseMap();
        }
    }
}
