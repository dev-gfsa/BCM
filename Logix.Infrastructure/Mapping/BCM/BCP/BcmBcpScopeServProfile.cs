using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpScopeServProfile : Profile //BcmBcpScopeVendor 
    {
        public BcmBcpScopeServProfile()
        {
            CreateMap<BcmBcpScopeServDto, BcmBcpScopeServ>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpScopeServEditDto, BcmBcpScopeServ>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpScopeServEditDto, BcmBcpScopeServDto>().ReverseMap();
        }
    }
}
