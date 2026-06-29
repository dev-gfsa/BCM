using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpScopeProfile : Profile //BcmBcpScope 
    {
        public BcmBcpScopeProfile()
        {
            CreateMap<BcmBcpScopeDto, BcmBcpScope>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpScopeEditDto, BcmBcpScopeDto>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpScopeEditDto, BcmBcpScope>().ReverseMap();
        }
    }
}
