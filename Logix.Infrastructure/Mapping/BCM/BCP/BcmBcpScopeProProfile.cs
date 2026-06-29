using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpScopeProProfile : Profile //BcmBcpScopePro 
    {
        public BcmBcpScopeProProfile()
        {
            CreateMap<BcmBcpScopeProDto, BcmBcpScopePro>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpScopeProEditDto, BcmBcpScopeProDto>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpScopeProEditDto, BcmBcpScopePro>().ReverseMap();
        }
    }
}
