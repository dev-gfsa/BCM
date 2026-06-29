using AutoMapper;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Domain.BCM.BCP;

namespace Logix.Infrastructure.Mapping.BCM.BCP
{
    public class BcmBcpScopeTypeProfile : Profile //BcpScopeType 
    {
        public BcmBcpScopeTypeProfile()
        {
            CreateMap<BcmBcpScopeTypeDto, BcmBcpScopeType>().ReverseMap();

            //Mapping CreateDto To Entity
            CreateMap<BcmBcpScopeTypeAddDto, BcmBcpScopeType>().ReverseMap();

            //Mapping EditDto To Entity
            CreateMap<BcmBcpScopeTypeEditDto, BcmBcpScopeType>().ReverseMap();
        }
    }
}
