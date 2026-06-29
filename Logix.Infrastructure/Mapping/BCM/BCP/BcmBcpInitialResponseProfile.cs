using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpInitialResponseProfile : Profile //BcpPlanAuthor 
    {
        public BcmBcpInitialResponseProfile()
        {
            CreateMap<BcmBcpInitialResponseDto, BcmBcpInitialResponse>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpPlanAuthorEditDto, BcmBcpInitialResponseDto>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpPlanAuthorEditDto, BcmBcpPlanAuthor>().ReverseMap();
        }
    }
}
